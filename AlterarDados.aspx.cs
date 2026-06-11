using MySql.Data.MySqlClient;
using System;
using System.Configuration;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SGI.sgi
{
    public partial class AlterarDados : System.Web.UI.Page
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["SGI_DB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("login.aspx");
                return;
            }

            // MUDANÇA 3: Lógica para exibir o painel de upload
            string userFuncao = Session["UserFuncao"]?.ToString() ?? "";
            if (userFuncao.Equals("Secretário", StringComparison.OrdinalIgnoreCase))
            {
                // Se o usuário é Secretário, o painel de upload fica visível
                pnlUploadFoto.Visible = true;
            }

            if (!IsPostBack)
            {
                CarregarDadosUsuario();
            }
        }

        private void CarregarDadosUsuario()
        {
            // Query atualizada para buscar o caminho da foto
            string selectQuery = "SELECT nome, cpf, telefone, endereco, estado_civil, email, caminho_foto FROM usuario WHERE id = @id";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    int userId = (int)Session["UserId"];

                    using (MySqlCommand selectCmd = new MySqlCommand(selectQuery, conn))
                    {
                        selectCmd.Parameters.AddWithValue("@id", userId);
                        using (MySqlDataReader dr = selectCmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                // Carrega os dados de texto...
                                lblNome.Text = "Nome: " + dr["nome"].ToString();
                                // ...

                                // Lógica para carregar a foto atual no painel do Secretário
                                if (pnlUploadFoto.Visible)
                                {
                                    if (!dr.IsDBNull(dr.GetOrdinal("caminho_foto")))
                                    {
                                        imgPerfil.ImageUrl = dr["caminho_foto"].ToString();
                                    }
                                    else
                                    {
                                        imgPerfil.ImageUrl = "~/img/perfil_default.png"; // Imagem padrão
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception ex) { /* Tratar erro */ }
            }
        }

        protected void btnAlterarDados_Click(object sender, EventArgs e)
        {
            string caminhoFotoParaSalvarNoDb = null;
            bool atualizarFoto = false;

            if (pnlUploadFoto.Visible && fuFotoPerfil.HasFile)
            {
                atualizarFoto = true;
                string extensao = Path.GetExtension(fuFotoPerfil.FileName).ToLower();
                if (extensao != ".jpg" && extensao != ".jpeg" && extensao != ".png")
                {
                    lblMensagem.Text = "Erro: Apenas imagens .jpg, .jpeg ou .png são permitidas.";
                    return;
                }
                string nomeArquivoUnico = Guid.NewGuid().ToString() + extensao;
                string caminhoParaSalvar = Server.MapPath("~/ProfileImages/") + nomeArquivoUnico;

                try
                {
                    // A CORREÇÃO: Garante que o diretório de destino existe.
                    Directory.CreateDirectory(Server.MapPath("~/ProfileImages/"));

                    // Salva o arquivo no servidor.
                    fuFotoPerfil.SaveAs(caminhoParaSalvar);

                    // Prepara o caminho para salvar no banco.
                    caminhoFotoParaSalvarNoDb = "~/ProfileImages/" + nomeArquivoUnico;
                }
                catch (Exception ex)
                {
                    lblMensagem.Text = "ERRO AO SALVAR IMAGEM: " + ex.Message;
                    return;
                }
            }

            // O resto da sua lógica de UPDATE no banco de dados continua aqui...
            string updateQuery = "UPDATE usuario SET telefone = @telefone, endereco = @endereco, estado_civil = @estado_civil, email = @email";
            if (atualizarFoto)
            {
                updateQuery += ", caminho_foto = @caminho_foto";
            }
            updateQuery += " WHERE id = @id";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (MySqlCommand updateCmd = new MySqlCommand(updateQuery, conn))
                    {
                        // ... (seus parâmetros de texto) ...
                        updateCmd.Parameters.AddWithValue("@telefone", txtTelefone.Text.Trim());
                        updateCmd.Parameters.AddWithValue("@endereco", txtEndereco.Text.Trim());
                        updateCmd.Parameters.AddWithValue("@estado_civil", ddlEstadoCivil.SelectedValue);
                        updateCmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());

                        if (atualizarFoto)
                        {
                            updateCmd.Parameters.AddWithValue("@caminho_foto", caminhoFotoParaSalvarNoDb);
                        }
                        updateCmd.Parameters.AddWithValue("@id", (int)Session["UserId"]);
                        updateCmd.ExecuteNonQuery();
                        lblMensagem.Text = "Dados alterados com sucesso!";

                        // Recarrega os dados na tela para mostrar a nova foto
                        CarregarDadosUsuario();
                    }
                }
                catch (Exception ex)
                {
                    lblMensagem.Text = "ERRO NO BANCO: " + ex.Message;
                }
            }
        }
        // Botão "Voltar" OTIMIZADO (lê da Session)
        protected void Button_Click(object sender, EventArgs e)
        {
            if (Session["UserFuncao"] != null)
            {
                RedirecionarPorCargo(Session["UserFuncao"].ToString());
            }
            else
            {
                Response.Redirect("Login.aspx"); // Segurança
            }
        }

        // Lógica de Redirecionamento SIMPLIFICADA
        private void RedirecionarPorCargo(string cargo)
        {
            switch (cargo.ToLower())
            {
                case "membro":
                    Response.Redirect("HomeMembro.aspx");
                    break;
                case "secretário":
                    Response.Redirect("HomeSecretaria.aspx");
                    break;
                default:
                    Response.Redirect("Login.aspx");
                    break;
            }
        }

        protected void Logout_Click(object sender, EventArgs e)
        {
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }
    }
}