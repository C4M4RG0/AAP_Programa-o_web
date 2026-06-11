using MySql.Data.MySqlClient;
using System;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using BCrypt.Net;

namespace SCEF.sgi
{
    public partial class CadastroFuncAdmin : System.Web.UI.Page
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["SCEF_DB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                VerificarAcesso();
            }
        }

        private void VerificarAcesso()
        {
            int totalUsuarios = 0;
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand("SELECT COUNT(id) FROM funcionario", conn);
                    totalUsuarios = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                MostrarMensagem("Falha crítica ao verificar o banco de dados: " + ex.Message);
                return;
            }

            var rbnFuncionario = (RadioButton)FindControl("rbnFuncionario");
            var rbnAdministrador = (RadioButton)FindControl("rbnAdministrador");
            var header = (HtmlControl)FindControl("header");

            if (totalUsuarios == 0)
            {
                MostrarMensagem("Configure o primeiro administrador do sistema.", false);
                header.Visible = false;
                rbnAdministrador.Checked = true;
                rbnAdministrador.Enabled = false;
                rbnFuncionario.Visible = false;
                TogglePasswordFields(false);
            }
            else
            {
                if (Session["UserFuncao"] == null || Session["UserFuncao"].ToString() != "Administrador")
                {
                    Response.Redirect("Login.aspx");
                }
                if (!IsPostBack)
                {
                    TogglePasswordFields(false);
                }
            }
        }

        protected void FuncaoSistema_CheckedChanged(object sender, EventArgs e)
        {
            var rbnFuncionario = (RadioButton)FindControl("rbnFuncionario");
            TogglePasswordFields(rbnFuncionario.Checked);
        }

        private void TogglePasswordFields(bool isFuncionario)
        {
            var passwordFields = (HtmlControl)FindControl("passwordFields");
            var rfvSenha = (RequiredFieldValidator)FindControl("rfvSenha");
            var rfvCsenha = (RequiredFieldValidator)FindControl("rfvCsenha");
            var txtSenha = (TextBox)FindControl("txtSenha");
            var txtCsenha = (TextBox)FindControl("txtCsenha");

            passwordFields.Visible = !isFuncionario;
            rfvSenha.Enabled = !isFuncionario;
            rfvCsenha.Enabled = !isFuncionario;

            if (isFuncionario)
            {
                txtSenha.Text = "";
                txtCsenha.Text = "";
            }
        }

        // ### MÉTODO ATUALIZADO ###
        protected void btnCriarConta_Click(object sender, EventArgs e)
        {
            // 1. Habilita/Desabilita os validadores dinâmicos ANTES de checar Page.IsValid
            var rbnFuncionario = (RadioButton)FindControl("rbnFuncionario");
            var rfvSenha = (RequiredFieldValidator)FindControl("rfvSenha");
            var rfvCsenha = (RequiredFieldValidator)FindControl("rfvCsenha");

            rfvSenha.Enabled = !rbnFuncionario.Checked;
            rfvCsenha.Enabled = !rbnFuncionario.Checked;

            // 2. Agora checa os validadores (incluindo o rfvData)
            if (!Page.IsValid)
            {
                return;
            }

            // --- Busca todos os controles ---
            var txtNome = (TextBox)FindControl("txtNome");
            var txtCpf = (TextBox)FindControl("txtCpf");
            var txtData = (TextBox)FindControl("txtData");
            var txtTelefone = (TextBox)FindControl("txtTelefone");
            var txtCep = (TextBox)FindControl("txtCep");
            var txtRua = (TextBox)FindControl("txtRua");
            var txtBairro = (TextBox)FindControl("txtBairro");
            var txtNumero = (TextBox)FindControl("txtNumero");
            var txtComplemento = (TextBox)FindControl("txtComplemento");
            var ddlEstadoCivil = (DropDownList)FindControl("ddlEstadoCivil");
            var txtEmail = (TextBox)FindControl("txtEmail");
            var txtSenha = (TextBox)FindControl("txtSenha");
            var txtCsenha = (TextBox)FindControl("txtCsenha");
            var fuFotoPerfil = (FileUpload)FindControl("fuFotoPerfil");

            // --- Validações de Negócio ---

            // ### CORREÇÃO DE ROBUSTEZ DA DATA ###
            // Tenta converter a data. Se o formato for inválido (ex: 30/02/2025),
            // o TryParse falha e mostramos um erro, em vez de crashar o sistema.
            DateTime dataNascimento;
            if (!DateTime.TryParse(txtData.Text, out dataNascimento))
            {
                MostrarMensagem("Por favor, insira uma data de nascimento em formato válido (ex: dd/mm/aaaa).");
                return;
            }
            // Agora podemos usar a variável 'dataNascimento' com segurança
            if (dataNascimento > DateTime.Now)
            {
                MostrarMensagem("A data de nascimento não pode ser no futuro.");
                return;
            }
            DateTime dataLimite = DateTime.Today.AddYears(-100); // Calcula a data exata 100 anos atrás
            if (dataNascimento < dataLimite)
            {
                MostrarMensagem("Data de nascimento inválida.");
                return;
            }
            // ### FIM DA CORREÇÃO ###

            if (txtNome.Text.Trim().Split(' ').Length < 2)
            {
                MostrarMensagem("Por favor, insira o nome completo.");
                return;
            }

            string funcaoSelecionada = GetSelectedFuncaoSistema();
            if (string.IsNullOrEmpty(funcaoSelecionada))
            {
                MostrarMensagem("Por favor, selecione uma função.");
                return;
            }

            string cpfApenasNumeros = new string(txtCpf.Text.Where(char.IsDigit).ToArray());
            string senhaHasheada;
            string status;

            if (funcaoSelecionada == "Administrador")
            {
                if (txtSenha.Text != txtCsenha.Text)
                {
                    MostrarMensagem("As senhas não coincidem.");
                    return;
                }
                if (!IsPasswordValid(txtSenha.Text))
                {
                    MostrarMensagem("A senha deve ter 8+ caracteres, maiúscula, minúscula, número e símbolo.");
                    return;
                }

                senhaHasheada = BCrypt.Net.BCrypt.HashPassword(txtSenha.Text);
                status = "Ativo";
            }
            else // (funcaoSelecionada == "Funcionario")
            {
                senhaHasheada = BCrypt.Net.BCrypt.HashPassword(cpfApenasNumeros);
                status = "Pendente";
            }

            // --- UPLOAD DA FOTO ---
            string caminhoFotoParaSalvarNoDb = null;
            if (fuFotoPerfil.HasFile)
            {
                string extensao = Path.GetExtension(fuFotoPerfil.FileName).ToLower();
                if (extensao != ".jpg" && extensao != ".jpeg" && extensao != ".png")
                {
                    MostrarMensagem("Erro: Apenas imagens .jpg, .jpeg ou .png são permitidas.");
                    return;
                }

                string nomeArquivoUnico = Guid.NewGuid().ToString() + extensao;
                string caminhoParaSalvar = Server.MapPath("~/FuncionarioImages/") + nomeArquivoUnico;

                try
                {
                    Directory.CreateDirectory(Server.MapPath("~/FuncionarioImages/"));
                    fuFotoPerfil.SaveAs(caminhoParaSalvar);
                    caminhoFotoParaSalvarNoDb = "~/FuncionarioImages/" + nomeArquivoUnico;
                }
                catch (Exception ex)
                {
                    MostrarMensagem("ERRO AO SALVAR IMAGEM: " + ex.Message);
                    return;
                }
            }

            // --- LÓGICA DE BANCO DE DADOS ---
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string checkUserQuery = "SELECT COUNT(*) FROM funcionario WHERE cpf = @cpf OR email = @email";
                    using (MySqlCommand checkCmd = new MySqlCommand(checkUserQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@cpf", cpfApenasNumeros);
                        checkCmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());

                        if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                        {
                            MostrarMensagem("Este CPF ou E-mail já está cadastrado no sistema.");
                            return;
                        }
                    }

                    string insertQuery = @"
                        INSERT INTO funcionario 
                        (nome, cpf, data_nascimento, telefone, cep, rua, bairro, numero, complemento, 
                         estado_civil, funcao, email, senha, status, caminho_foto) 
                        VALUES 
                        (@nome, @cpf, @data_nascimento, @telefone, @cep, @rua, @bairro, @numero, @complemento,
                         @estado_civil, @funcao, @email, @senha, @status, @caminho_foto)";

                    using (MySqlCommand insertCmd = new MySqlCommand(insertQuery, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@nome", txtNome.Text.Trim());
                        insertCmd.Parameters.AddWithValue("@cpf", cpfApenasNumeros);

                        // ### CORREÇÃO DE ROBUSTEZ DA DATA (USANDO A VARIÁVEL) ###
                        insertCmd.Parameters.AddWithValue("@data_nascimento", dataNascimento);

                        insertCmd.Parameters.AddWithValue("@telefone", txtTelefone.Text.Trim());
                        insertCmd.Parameters.AddWithValue("@cep", txtCep.Text.Trim());
                        insertCmd.Parameters.AddWithValue("@rua", txtRua.Text.Trim());
                        insertCmd.Parameters.AddWithValue("@bairro", txtBairro.Text.Trim());
                        insertCmd.Parameters.AddWithValue("@numero", txtNumero.Text.Trim());
                        insertCmd.Parameters.AddWithValue("@complemento", string.IsNullOrEmpty(txtComplemento.Text) ? (object)DBNull.Value : txtComplemento.Text.Trim());
                        insertCmd.Parameters.AddWithValue("@estado_civil", ddlEstadoCivil.SelectedValue);
                        insertCmd.Parameters.AddWithValue("@funcao", funcaoSelecionada);
                        insertCmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                        insertCmd.Parameters.AddWithValue("@senha", senhaHasheada);
                        insertCmd.Parameters.AddWithValue("@status", status);

                        if (caminhoFotoParaSalvarNoDb != null)
                            insertCmd.Parameters.AddWithValue("@caminho_foto", caminhoFotoParaSalvarNoDb);
                        else
                            insertCmd.Parameters.AddWithValue("@caminho_foto", DBNull.Value);

                        insertCmd.ExecuteNonQuery();
                        MostrarMensagem("Usuário cadastrado com sucesso!", false);
                        LimparFormulario();

                        var header = (HtmlControl)FindControl("header");
                        if (header != null && header.Visible == false)
                        {
                            Response.Redirect("Login.aspx");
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

        private string GetSelectedFuncaoSistema()
        {
            var rbnFuncionario = (RadioButton)FindControl("rbnFuncionario");
            var rbnAdministrador = (RadioButton)FindControl("rbnAdministrador");

            if (rbnFuncionario.Checked) return "Funcionario";
            if (rbnAdministrador.Checked) return "Administrador";
            return string.Empty;
        }

        private bool IsPasswordValid(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 8) return false;
            return password.Any(char.IsUpper) && password.Any(char.IsLower) && password.Any(char.IsDigit) && password.Any(c => !char.IsLetterOrDigit(c));
        }

        private void LimparFormulario()
        {
            // Limpa todos os campos
            ((TextBox)FindControl("txtNome")).Text = string.Empty;
            ((TextBox)FindControl("txtCpf")).Text = string.Empty;
            ((TextBox)FindControl("txtData")).Text = string.Empty;
            ((TextBox)FindControl("txtTelefone")).Text = string.Empty;
            ((TextBox)FindControl("txtCep")).Text = string.Empty;
            ((TextBox)FindControl("txtRua")).Text = string.Empty;
            ((TextBox)FindControl("txtBairro")).Text = string.Empty;
            ((TextBox)FindControl("txtNumero")).Text = string.Empty;
            ((TextBox)FindControl("txtComplemento")).Text = string.Empty;
            ((TextBox)FindControl("txtEmail")).Text = string.Empty;
            ((TextBox)FindControl("txtSenha")).Text = string.Empty;
            ((TextBox)FindControl("txtCsenha")).Text = string.Empty;

            ((DropDownList)FindControl("ddlEstadoCivil")).SelectedIndex = 0;

            ((RadioButton)FindControl("rbnFuncionario")).Checked = false;
            ((RadioButton)FindControl("rbnAdministrador")).Checked = false;

            ((Image)FindControl("imgPreview")).ImageUrl = "../src/images/perfil_default.png";

            // Re-esconde os campos de senha
            TogglePasswordFields(false);
        }

        protected void Logout_Click(object sender, EventArgs e)
        {
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }
    }
}