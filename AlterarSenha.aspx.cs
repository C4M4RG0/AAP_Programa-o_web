using MySql.Data.MySqlClient;
using System;
using System.Configuration;
using System.Linq; // Para IsPasswordValid
using System.Web.UI;
using System.Web.UI.HtmlControls; // Para o linkVoltar
using System.Web.UI.WebControls;
using BCrypt.Net;

// MUDANÇA 1: Namespace e Classe atualizados
namespace SCEF.sgi
{
    public partial class AlterarSenha : System.Web.UI.Page
    {
        // MUDANÇA 2: Connection String atualizada
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["SCEF_DB"].ConnectionString;
        private int userId; // Guarda o ID do usuário logado

        protected void Page_Load(object sender, EventArgs e)
        {
            // Segurança: Garante que o usuário está logado
            if (Session["UserId"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            userId = (int)Session["UserId"];

            if (!IsPostBack)
            {
                CarregarDadosUsuario();
            }
        }

        private void CarregarDadosUsuario()
        {
            // Pega o nome e a função da Sessão para personalizar a página
            string nomeUsuario = Session["UserName"]?.ToString() ?? "Usuário";
            string funcao = Session["UserFunca"]?.ToString() ?? "Funcionario";

            if (FindControl("lblNomeUsuario") is Label lblNome)
            {
                lblNome.Text = nomeUsuario;
            }

            // Ajusta o link de "Voltar"
            if (FindControl("linkVoltar") is HtmlAnchor linkVoltar)
            {
                if (funcao.Equals("Administrador", StringComparison.OrdinalIgnoreCase))
                {
                    linkVoltar.HRef = "InicioAdm.aspx";
                }
                else
                {
                    linkVoltar.HRef = "InicioFunc.aspx";
                }
            }
        }

        protected void btnConfirmarAlteracao_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            // MUDANÇA 3: Usando FindControl para segurança
            var txtSenhaAntiga = (TextBox)FindControl("txtSenhaAntiga");
            var txtNovaSenha = (TextBox)FindControl("txtNovaSenha");
            var txtConfirmarNovaSenha = (TextBox)FindControl("txtConfirmarNovaSenha");

            string senhaAntigaDigitada = txtSenhaAntiga.Text;
            string novaSenha = txtNovaSenha.Text;
            string confirmacaoSenha = txtConfirmarNovaSenha.Text;

            // --- Validações de Negócio ---

            if (novaSenha != confirmacaoSenha)
            {
                MostrarMensagem("A nova senha e a confirmação não coincidem.");
                return;
            }

            if (!IsPasswordValid(novaSenha))
            {
                MostrarMensagem("A senha deve ter 8+ caracteres, maiúscula, minúscula, número e símbolo.");
                return;
            }

            // --- Lógica de Banco de Dados ---
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    // 1. Buscar a senha antiga (hash) no banco
                    string storedSenhaHash = null;
                    string queryHash = "SELECT senha FROM funcionario WHERE id = @id";
                    using (MySqlCommand cmdHash = new MySqlCommand(queryHash, conn))
                    {
                        cmdHash.Parameters.AddWithValue("@id", userId);
                        object result = cmdHash.ExecuteScalar();
                        if (result != null)
                        {
                            storedSenhaHash = result.ToString();
                        }
                    }

                    if (string.IsNullOrEmpty(storedSenhaHash))
                    {
                        MostrarMensagem("Erro: Usuário não encontrado.");
                        return;
                    }

                    // 2. Verificar se a senha antiga digitada bate com o hash (BCrypt)
                    if (!BCrypt.Net.BCrypt.Verify(senhaAntigaDigitada, storedSenhaHash))
                    {
                        MostrarMensagem("A senha antiga está incorreta.");
                        return;
                    }

                    // 3. Se bateu, salvar o hash da nova senha
                    string novaSenhaHasheada = BCrypt.Net.BCrypt.HashPassword(novaSenha);
                    string updateQuery = "UPDATE funcionario SET senha = @senha WHERE id = @id";

                    using (MySqlCommand updateCmd = new MySqlCommand(updateQuery, conn))
                    {
                        updateCmd.Parameters.AddWithValue("@senha", novaSenhaHasheada);
                        updateCmd.Parameters.AddWithValue("@id", userId);
                        int rowsAffected = updateCmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MostrarMensagem("Senha alterada com sucesso!", false);
                            // Limpa os campos após o sucesso
                            txtSenhaAntiga.Text = "";
                            txtNovaSenha.Text = "";
                            txtConfirmarNovaSenha.Text = "";
                        }
                        else
                        {
                            MostrarMensagem("Erro ao atualizar a senha no banco.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MostrarMensagem("ERRO DETALHADO: " + ex.Message);
                }
            }
        }

        // --- MÉTODOS DE AJUDA ---

        private void MostrarMensagem(string mensagem, bool isError = true)
        {
            if (FindControl("lblMensagem") is Label lbl)
            {
                lbl.Text = mensagem;
                lbl.ForeColor = isError ? System.Drawing.Color.Red : System.Drawing.Color.Green;
            }
        }

        private bool IsPasswordValid(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 8) return false;
            return password.Any(char.IsUpper) && password.Any(char.IsLower) && password.Any(char.IsDigit) && password.Any(c => !char.IsLetterOrDigit(c));
        }
    }
}