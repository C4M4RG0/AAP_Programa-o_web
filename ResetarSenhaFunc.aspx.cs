using MySql.Data.MySqlClient;
using System;
using System.Configuration;
using System.Linq; // Para limpar o CPF
using System.Web.UI;
using System.Web.UI.WebControls; // Para os Labels
using BCrypt.Net;

// MUDANÇA 1: Namespace e Classe atualizados
namespace SCEF.sgi
{
    public partial class ResetarSenhaFunc : System.Web.UI.Page
    {
        // MUDANÇA 2: Connection String atualizada
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["SCEF_DB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            // MUDANÇA 3: Segurança corrigida para "Administrador" e "UserFuncao"
            if (Session["UserId"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            // Apenas o "Administrador" pode acessar esta página
            string userFuncao = Session["UserFuncao"]?.ToString() ?? "";
            if (!userFuncao.Equals("Administrador", StringComparison.OrdinalIgnoreCase))
            {
                // Se não for admin, é expulso para a página inicial correspondente
                if (userFuncao.Equals("Funcionario", StringComparison.OrdinalIgnoreCase))
                {
                    Response.Redirect("InicioFunc.aspx");
                }
                else
                {
                    Response.Redirect("Login.aspx");
                }
                return;
            }
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            // Limpa mensagens e campos antes de uma nova busca
            MostrarMensagem(""); // Limpa mensagem
            var lblNome = (Label)FindControl("lblNomeUsuario");
            var lblTel = (Label)FindControl("lblTelefoneUsuario");
            var lblFuncao = (Label)FindControl("lblFuncaoUsuario");
            var btnReset = (Button)FindControl("btnResetarSenha");
            var imgFoto = (Image)FindControl("imgFotoFuncionario"); // Encontra o controle de imagem

            // Reseta os campos e a imagem padrão
            if (lblNome != null) lblNome.Text = "";
            if (lblTel != null) lblTel.Text = "";
            if (lblFuncao != null) lblFuncao.Text = "";
            if (btnReset != null) btnReset.Enabled = false;
            if (imgFoto != null) imgFoto.ImageUrl = ResolveUrl("../src/images/perfil_default.png"); // Volta para a imagem padrão

            // MUDANÇA: Query agora busca também o caminho_foto
            string selectQuery = "SELECT nome, telefone, funcao, caminho_foto FROM funcionario WHERE cpf = @cpf";
            string cpfBusca = new string(((TextBox)FindControl("txtCpf")).Text.Where(char.IsDigit).ToArray());

            if (string.IsNullOrEmpty(cpfBusca))
            {
                MostrarMensagem("CPF não pode estar vazio.");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (MySqlCommand selectCmd = new MySqlCommand(selectQuery, conn))
                    {
                        selectCmd.Parameters.AddWithValue("@cpf", cpfBusca);
                        using (MySqlDataReader dr = selectCmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                // Preenche os Labels
                                if (lblNome != null) lblNome.Text = "Nome: " + dr["nome"].ToString();
                                if (lblTel != null) lblTel.Text = "Telefone: " + dr["telefone"].ToString();
                                if (lblFuncao != null) lblFuncao.Text = "Função: " + dr["funcao"].ToString();

                                // MUDANÇA: Processa o caminho da foto
                                string caminhoFoto = dr["caminho_foto"] != DBNull.Value ? dr["caminho_foto"].ToString() : null;

                                if (imgFoto != null)
                                {
                                    if (!string.IsNullOrEmpty(caminhoFoto))
                                    {
                                        // Usa ResolveUrl para garantir que o caminho relativo funcione
                                        imgFoto.ImageUrl = ResolveUrl(caminhoFoto);
                                    }
                                    // Se caminhoFoto for nulo ou vazio, a imagem padrão já foi definida no início.
                                }

                                // Habilita o botão de reset
                                if (btnReset != null) btnReset.Enabled = true;
                            }
                            else
                            {
                                MostrarMensagem("Funcionário não encontrado.");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MostrarMensagem("Erro ao buscar usuário: " + ex.Message);
                    // Reseta a imagem em caso de erro também
                    if (imgFoto != null) imgFoto.ImageUrl = ResolveUrl("../src/images/perfil_default.png");
                }
            }
        }

        // MUDANÇA 5: Nome do evento atualizado para "btnResetarSenha_Click"
        protected void btnResetarSenha_Click(object sender, EventArgs e)
        {
            string cpfParaResetar = new string(((TextBox)FindControl("txtCpf")).Text.Where(char.IsDigit).ToArray());

            if (string.IsNullOrEmpty(cpfParaResetar))
            {
                MostrarMensagem("O CPF do usuário a ser resetado não pode estar vazio.");
                return;
            }

            string novaSenhaHasheada = BCrypt.Net.BCrypt.HashPassword(cpfParaResetar);

            // MUDANÇA 6: Query ATUALIZA SENHA e define STATUS = 'Pendente'
            string updateQuery = "UPDATE funcionario SET senha = @senha, status = 'Pendente' WHERE cpf = @cpf";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (MySqlCommand updateCmd = new MySqlCommand(updateQuery, conn))
                    {
                        updateCmd.Parameters.AddWithValue("@senha", novaSenhaHasheada);
                        updateCmd.Parameters.AddWithValue("@cpf", cpfParaResetar);

                        int rowsAffected = updateCmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MostrarMensagem("Senha resetada com sucesso para o CPF. O funcionário deverá criar uma nova senha no próximo login.", false);
                            // Limpa os campos após o sucesso
                            ((Label)FindControl("lblNomeUsuario")).Text = "";
                            ((Label)FindControl("lblTelefoneUsuario")).Text = "";
                            ((Label)FindControl("lblFuncaoUsuario")).Text = "";
                            ((Button)FindControl("btnResetarSenha")).Enabled = false;
                        }
                        else
                        {
                            MostrarMensagem("Erro: usuário não encontrado para atualização.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MostrarMensagem("Ocorreu um erro ao alterar a senha: " + ex.Message);
                }
            }
        }

        private void MostrarMensagem(string mensagem, bool isError = true)
        {
            if (FindControl("lblMensagem") is Label lbl)
            {
                lbl.Text = mensagem;
                lbl.ForeColor = isError ? System.Drawing.Color.Red : System.Drawing.Color.Green;
            }
        }

        protected void Logout_Click(object sender, EventArgs e)
        {
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }
    }
}