using BCrypt.Net;
using MySql.Data.MySqlClient;
using System;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls; // Adicionado para HyperLink e Label

// Namespace atualizado para o novo projeto
namespace SCEF.sgi
{
    public partial class login : System.Web.UI.Page
    {
        // Connection string atualizada para o banco da farmácia
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["SCEF_DB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Implementa sua regra de "primeiro acesso"
                VerificarSeBancoEstaVazio();
            }
        }

        /// <summary>
        /// Define a mensagem de erro no Label da tela.
        /// </summary>
        private void MostrarMensagem(string mensagem)
        {
            if (FindControl("lblMensagem") is Label lbl)
            {
                lbl.Text = mensagem;
            }
        }

        /// <summary>
        /// Verifica se existe algum funcionário cadastrado no banco.
        /// Se não houver, exibe o link para cadastrar o primeiro ADM.
        /// </summary>
        private void VerificarSeBancoEstaVazio()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand("SELECT COUNT(id) FROM funcionario", conn);
                    int totalUsuarios = Convert.ToInt32(cmd.ExecuteScalar());

                    if (totalUsuarios == 0)
                    {
                        if (FindControl("hlCadastrar") is HyperLink hl)
                        {
                            hl.Visible = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MostrarMensagem("Falha ao verificar o banco de dados: " + ex.Message);
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            MostrarMensagem(""); // Limpa mensagens anteriores

            // Busca os TextBoxes
            TextBox txtCpf = (TextBox)FindControl("txtCpf");
            TextBox txtSenha = (TextBox)FindControl("txtSenha");

            string cpf = txtCpf.Text.Trim();
            string senhaDigitada = txtSenha.Text.Trim();

            if (string.IsNullOrEmpty(cpf) || string.IsNullOrEmpty(senhaDigitada))
            {
                MostrarMensagem("Por favor, preencha o CPF e a senha.");
                return;
            }

            string selectQuery = "SELECT id, senha, funcao, status, nome FROM funcionario WHERE cpf = @cpf";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string cpfApenasNumeros = new string(cpf.Where(char.IsDigit).ToArray());

                    MySqlCommand command = new MySqlCommand(selectQuery, conn);
                    command.Parameters.AddWithValue("@cpf", cpfApenasNumeros);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string storedSenhaHash = reader["senha"].ToString();

                            if (BCrypt.Net.BCrypt.Verify(senhaDigitada, storedSenhaHash))
                            {
                                int userId = Convert.ToInt32(reader["id"]);
                                string nomeUsuario = reader["nome"].ToString();
                                string funcao = reader["funcao"].ToString();
                                string status = reader["status"].ToString();

                                Session["UserId"] = userId;
                                Session["UserName"] = nomeUsuario;
                                Session["UserFuncao"] = funcao;

                                if (status == "Pendente")
                                {
                                    Response.Redirect("CriarSenha.aspx");
                                }
                                else if (status == "Ativo")
                                {
                                    switch (funcao)
                                    {
                                        case "Administrador":
                                            Response.Redirect("InicioAdm.aspx");
                                            break;
                                        case "Funcionario":
                                            Response.Redirect("InicioFunc.aspx");
                                            break;
                                        default:
                                            MostrarMensagem("Função de usuário não reconhecida.");
                                            break;
                                    }
                                }
                                else
                                {
                                    MostrarMensagem("Usuário com status inválido. Contate o suporte.");
                                }
                            }
                            else
                            {
                                MostrarMensagem("CPF ou Senha inválidos.");
                            }
                        }
                        else
                        {
                            MostrarMensagem("CPF não encontrado.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MostrarMensagem("ERRO DETALHADO: " + ex.Message);
                }
            }
        }
    }
}