using MySql.Data.MySqlClient;
using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

// MUDANÇA 1: Namespace e Classe atualizados
namespace SCEF.sgi
{
    public partial class RelatorioOperacao : System.Web.UI.Page
    {
        // MUDANÇA 2: Connection String atualizada
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["SCEF_DB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            // MUDANÇA 3: Segurança atualizada para "Administrador"
            if (Session["UserFuncao"] == null || !Session["UserFuncao"].ToString().Equals("Administrador", StringComparison.OrdinalIgnoreCase))
            {
                Response.Redirect("InicioFunc.aspx"); // Ou AcessoNegado.aspx
                return;
            }

            if (!IsPostBack)
            {
                PreencherFiltros();
                CarregarRelatorios();
            }
        }

        // PreencherFiltros (Sem alteração, está ótimo)
        private void PreencherFiltros()
        {
            for (int i = 1; i <= 12; i++)
            {
                ddlMes.Items.Add(new ListItem(new DateTime(2000, i, 1).ToString("MMMM"), i.ToString()));
            }
            int anoAtual = DateTime.Now.Year;
            for (int i = 0; i < 5; i++)
            {
                ddlAno.Items.Add((anoAtual - i).ToString());
            }
            ddlMes.SelectedValue = DateTime.Now.Month.ToString();
            ddlAno.SelectedValue = anoAtual.ToString();
        }

        // Evento disparado quando o usuário muda o mês ou o ano
        protected void Filtro_Changed(object sender, EventArgs e)
        {
            CarregarRelatorios();
        }

        private void CarregarRelatorios()
        {
            int mes = Convert.ToInt32(ddlMes.SelectedValue);
            int ano = Convert.ToInt32(ddlAno.SelectedValue);

            CarregarResumo(mes, ano);
            CarregarMovimentacoes(mes, ano);
        }

        // MUDANÇA 4: CarregarResumo atualizado para calcular VALOR (R$)
        private void CarregarResumo(int mes, int ano)
        {
            // Query agora soma o PREÇO e também CONTA os itens
            string query = @"
                SELECT 
                    m.tipo_movimento,
                    SUM(ei.preco) as valor_total,
                    COUNT(m.id) as total_itens
                FROM movimentacoes m
                JOIN estoque_itens ei ON m.item_id = ei.id
                WHERE MONTH(m.data_movimento) = @mes AND YEAR(m.data_movimento) = @ano
                GROUP BY m.tipo_movimento;
            ";

            decimal valorEntradas = 0;
            decimal valorSaidas = 0;
            int totalItens = 0;

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@mes", mes);
                    cmd.Parameters.AddWithValue("@ano", ano);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int count = Convert.ToInt32(reader["total_itens"]);
                            decimal valor = Convert.ToDecimal(reader["valor_total"]);
                            totalItens += count;

                            if (reader["tipo_movimento"].ToString() == "Entrada")
                                valorEntradas = valor;
                            else if (reader["tipo_movimento"].ToString() == "Saída")
                                valorSaidas = valor;
                        }
                    }
                }
            }

            // Atualiza os labels
            lblValorEntradas.Text = valorEntradas.ToString("C2"); // "C2" formata como R$ 0,00
            lblValorSaidas.Text = valorSaidas.ToString("C2");
            lblTotalItens.Text = totalItens.ToString();

            // Lógica de Cestas removida
        }

        // MUDANÇA 5: CarregarMovimentacoes atualizado para SCEF
        private void CarregarMovimentacoes(int mes, int ano)
        {
            // Query junta com 'funcionario' (em vez de 'usuario') e busca 'preco' e 'data_validade'
            string query = @"
                SELECT 
                    p.nome AS produto_nome,
                    m.tipo_movimento,
                    m.data_movimento AS data_hora,
                    f.nome AS funcionario_nome,
                    ei.preco,
                    ei.data_validade
                FROM movimentacoes m
                JOIN estoque_itens ei ON m.item_id = ei.id
                JOIN produtos p ON ei.produto_id = p.id
                JOIN funcionario f ON m.usuario_id = f.id
                WHERE MONTH(m.data_movimento) = @mes AND YEAR(m.data_movimento) = @ano
                ORDER BY m.data_movimento DESC;
            ";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                using (MySqlDataAdapter da = new MySqlDataAdapter(query, conn))
                {
                    da.SelectCommand.Parameters.AddWithValue("@mes", mes);
                    da.SelectCommand.Parameters.AddWithValue("@ano", ano);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvMovimentacoes.DataSource = dt;
                    gvMovimentacoes.DataBind();
                }
            }
        }

        protected void Logout_Click(object sender, EventArgs e)
        {
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }
    }
}