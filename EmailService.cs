using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net.Mail;
using System.Text;

namespace SGI.sgi
{
    public class EmailService
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["SGI_DB"].ConnectionString;

        // Método principal que orquestra todo o processo
        public bool EnviarNotificacaoDeVencimento()
        {
            try
            {
                // 1. Busca a lista de e-mails de todos os secretários
                List<string> emailsSecretarios = BuscarEmailsSecretarios();
                if (emailsSecretarios.Count == 0)
                {
                    return false; // Não há para quem enviar, para a operação.
                }

                // 2. Busca as duas listas de produtos: os que vão vencer e os que já venceram
                List<Tuple<string, DateTime>> produtosVencendo = BuscarProdutosProximosAoVencimento();
                List<Tuple<string, DateTime>> produtosVencidos = BuscarProdutosVencidos();

                // 3. Se não há nenhum produto em nenhuma das listas, não faz nada.
                if (produtosVencendo.Count == 0 && produtosVencidos.Count == 0)
                {
                    return true; // Operação concluída com sucesso (sem nada a notificar).
                }

                // 4. Monta o corpo do e-mail com as duas listas
                string corpoEmail = MontarCorpoEmail(produtosVencendo, produtosVencidos);
                string assunto = "Alerta de Vencimento de Produtos - Sistema SGI";

                // 5. Envia o e-mail para cada secretário encontrado
                foreach (string emailDestinatario in emailsSecretarios)
                {
                    EnviarEmail(assunto, corpoEmail, emailDestinatario);
                }

                return true; // Sucesso!
            }
            catch (Exception ex)
            {
                // Em um sistema real, você logaria o erro 'ex' em um arquivo de log.
                return false; // Indica que a operação falhou.
            }
        }

        // --- MÉTODOS DE BUSCA NO BANCO DE DADOS ---

        private List<string> BuscarEmailsSecretarios()
        {
            var emails = new List<string>();
            string query = "SELECT email FROM usuario WHERE funcao = 'Secretário'";
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        emails.Add(reader["email"].ToString());
                    }
                }
            }
            return emails;
        }

        private List<Tuple<string, DateTime>> BuscarProdutosProximosAoVencimento()
        {
            var produtos = new List<Tuple<string, DateTime>>();
            string query = @"
                SELECT p.nome, ei.data_validade 
                FROM estoque_itens ei JOIN produtos p ON ei.produto_id = p.id
                WHERE ei.data_saida IS NULL AND ei.data_validade BETWEEN CURDATE() AND DATE_ADD(CURDATE(), INTERVAL 7 DAY)
                ORDER BY ei.data_validade ASC;";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        produtos.Add(new Tuple<string, DateTime>(reader["nome"].ToString(), Convert.ToDateTime(reader["data_validade"])));
                    }
                }
            }
            return produtos;
        }

        private List<Tuple<string, DateTime>> BuscarProdutosVencidos()
        {
            var produtos = new List<Tuple<string, DateTime>>();
            string query = @"
                SELECT p.nome, ei.data_validade 
                FROM estoque_itens ei JOIN produtos p ON ei.produto_id = p.id
                WHERE ei.data_saida IS NULL AND ei.data_validade < CURDATE()
                ORDER BY ei.data_validade ASC;";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        produtos.Add(new Tuple<string, DateTime>(reader["nome"].ToString(), Convert.ToDateTime(reader["data_validade"])));
                    }
                }
            }
            return produtos;
        }

        // --- MONTAGEM E ENVIO DO E-MAIL ---
        private string MontarCorpoEmail(List<Tuple<string, DateTime>> produtosVencendo, List<Tuple<string, DateTime>> produtosVencidos)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<html><body style='font-family: Arial, sans-serif;'>");
            sb.Append("<h2>Alerta de Vencimento de Produtos</h2>");

            // Seção de produtos JÁ VENCIDOS (em vermelho)
            if (produtosVencidos.Count > 0)
            {
                sb.Append("<h3 style='color: #721c24; background-color: #f8d7da; padding: 10px; border-radius: 5px;'>Atenção: Produtos Vencidos!</h3>");
                sb.Append("<p>Os seguintes itens no estoque JÁ PASSARAM da data de validade e precisam de atenção imediata:</p>");
                sb.Append("<table border='1' cellpadding='8' style='border-collapse: collapse; width: 100%;'>");
                sb.Append("<tr style='background-color: #dc3545; color: white;'><th>Produto</th><th>Venceu em</th></tr>");
                foreach (var produto in produtosVencidos)
                {
                    sb.Append($"<tr><td>{produto.Item1}</td><td>{produto.Item2:dd/MM/yyyy}</td></tr>");
                }
                sb.Append("</table><br/>");
            }

            // Seção de produtos PRÓXIMOS AO VENCIMENTO (em amarelo)
            if (produtosVencendo.Count > 0)
            {
                sb.Append("<h3 style='color: #856404; background-color: #fff3cd; padding: 10px; border-radius: 5px;'>Produtos Próximos ao Vencimento</h3>");
                sb.Append("<p>Os seguintes itens no estoque estão próximos da data de validade:</p>");
                sb.Append("<table border='1' cellpadding='8' style='border-collapse: collapse; width: 100%;'>");
                sb.Append("<tr style='background-color: #ffc107; color: black;'><th>Produto</th><th>Vence em</th></tr>");
                foreach (var produto in produtosVencendo)
                {
                    sb.Append($"<tr><td>{produto.Item1}</td><td>{produto.Item2:dd/MM/yyyy}</td></tr>");
                }
                sb.Append("</table>");
            }

            sb.Append("<br/><p>Por favor, verifique o estoque para planejar a distribuição.</p></body></html>");
            return sb.ToString();
        }

        private void EnviarEmail(string assunto, string corpo, string destinatario)
        {
            string remetenteEmail = ConfigurationManager.AppSettings["EmailRemetente"];

            MailMessage mailMessage = new MailMessage();
            mailMessage.To.Add(destinatario);
            mailMessage.From = new MailAddress(remetenteEmail, "Sistema de Gestão SGI"); // Nome amigável
            mailMessage.Subject = assunto;
            mailMessage.Body = corpo;
            mailMessage.IsBodyHtml = true;

            // O SmtpClient usa as configurações do web.config automaticamente
            SmtpClient smtpClient = new SmtpClient();
            smtpClient.Send(mailMessage);
        }
    }
}