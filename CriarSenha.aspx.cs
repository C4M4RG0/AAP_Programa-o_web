using MySql.Data.MySqlClient;
using System;
using System.Configuration;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls; // Adicionado
using BCrypt.Net;

// MUDANÇA 1: Namespace e Classe atualizados
namespace SCEF.sgi
{
    public partial class CriarSenha : System.Web.UI.Page
    {
        // MUDANÇA 2: Connection String atualizada
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["SCEF_DB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Verificação de segurança: Se não há usuário na sessão, redireciona para o login.
            if (Session["UserId"] == null)
            {
                Response.Redirect("Login.aspx");
                return; // Impede o resto da página de carregar
            }

            if (!IsPostBack)
            {
                LoadUserData((int)Session["UserId"]);
            }
        }

        // MUDANÇA 3: Helper para encontrar o Label e definir mensagem
        private void MostrarMensagem(string mensagem, bool isError = true)
        {
            if (FindControl("lblMensagem") is Label lbl)
            {
                lbl.Text = mensagem;
                lbl.ForeColor = isError ? System.Drawing.Color.Red : System.Drawing.Color.Green;
            }
        }

        private void LoadUserData(int userId)
        {
            // MUDANÇA 4: Query atualizada para a tabela 'funcionario'
            string selectQuery = "SELECT nome, cpf FROM funcionario WHERE id = @id";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (MySqlCommand selectCmd = new MySqlCommand(selectQuery, conn))
                    {
                        selectCmd.Parameters.AddWithValue("@id", userId);

                        using (MySqlDataReader reader = selectCmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // MUDANÇA 5: Usando FindControl para os Labels
                                if (FindControl("lblNome") is Label lblNome)
                                {
                                    lblNome.Text = reader["nome"].ToString();
                                }
                                if (FindControl("lblCPF") is Label lblCPF)
                                {
                                    // Você pode querer aplicar uma máscara no CPF aqui futuramente
                                    lblCPF.Text = reader["cpf"].ToString();
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MostrarMensagem("Erro ao carregar os dados do usuário: " + ex.Message);
                }
            }
        }

        protected void btnAlterarSenha_Click(object sender, EventArgs e)
        {
            // MUDANÇA 6: Usando FindControl para os TextBoxes
            var txtSenha = (TextBox)FindControl("txtSenha");
            var txtConfirmarSenha = (TextBox)FindControl("txtConfirmarSenha");

            string novaSenha = txtSenha.Text;
            string confirmacaoSenha = txtConfirmarSenha.Text;

            if (!IsPasswordValid(novaSenha))
            {
                MostrarMensagem("A senha deve ter 8+ caracteres, maiúscula, minúscula, número e símbolo.");
                return;
            }

            if (novaSenha != confirmacaoSenha)
            {
                MostrarMensagem("As senhas não coincidem.");
                return;
            }

            if (Session["UserId"] != null)
            {
                // MUDANÇA 7: Chamando a nova função
                UpdatePasswordAndStatus((int)Session["UserId"], novaSenha);
            }
        }

        // MUDANÇA 8: Função atualizada para mudar o STATUS
        private void UpdatePasswordAndStatus(int userId, string novaSenha)
        {
            string senhaHasheada = BCrypt.Net.BCrypt.HashPassword(novaSenha);

            // ATENÇÃO: Esta query agora também define o status = 'Ativo'
            string updateQuery = "UPDATE funcionario SET senha = @senha, status = 'Ativo' WHERE id = @id";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (MySqlCommand updateCmd = new MySqlCommand(updateQuery, conn))
                    {
                        updateCmd.Parameters.AddWithValue("@senha", senhaHasheada);
                        updateCmd.Parameters.AddWithValue("@id", userId);

                        int rowsAffected = updateCmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MostrarMensagem("Senha criada com sucesso! Você será redirecionado.", false);

                            // MUDANÇA 9: Redireciona para a página INICIAL, não para o Login
                            string redirectUrl = "InicioFunc.aspx";
                            ClientScript.RegisterStartupScript(this.GetType(), "redirect",
                                $"setTimeout(function() {{ window.location = '{redirectUrl}'; }}, 3000);", true);
                        }
                        else
                        {
                            MostrarMensagem("Erro ao alterar a senha (usuário não encontrado).");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MostrarMensagem("Ocorreu um erro no banco de dados: " + ex.Message);
                }
            }
        }

        private bool IsPasswordValid(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 8) return false;

            return password.Any(char.IsUpper) &&
                   password.Any(char.IsLower) &&
                   password.Any(char.IsDigit) &&
                   password.Any(c => !char.IsLetterOrDigit(c));
        }
    }
}