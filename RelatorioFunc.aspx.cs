using MySql.Data.MySqlClient;
using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

// MUDANÇA 1: Namespace e Classe atualizados
namespace SCEF.sgi
{
    public partial class RelatorioFunc : System.Web.UI.Page
    {
        // MUDANÇA 2: Connection String atualizada
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["SCEF_DB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            // MUDANÇA 3: Segurança atualizada para "Administrador"
            if (Session["UserFuncao"] == null || !Session["UserFuncao"].ToString().Equals("Administrador", StringComparison.OrdinalIgnoreCase))
            {
                // Se não for admin, é expulso
                Response.Redirect("InicioFunc.aspx"); // Ou qualquer página de "Acesso Negado"
                return;
            }
            if (!IsPostBack)
            {
                CarregarUsuarios(null);
            }
        }

        private void CarregarUsuarios(string nome)
        {
            // MUDANÇA 4: Query atualizada para tabela 'funcionario' e colunas corretas
            string query = @"
                SELECT id, nome, cpf, data_nascimento, email, funcao, 
                       telefone, status, data_admissao, observacoes, data_desligamento 
                FROM funcionario";

            if (!string.IsNullOrEmpty(nome))
            {
                query += " WHERE nome LIKE @nome";
            }

            // MUDANÇA 5: Ordenação atualizada para 'data_desligamento'
            query += " ORDER BY data_desligamento IS NULL DESC, nome ASC";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                DataTable dt = new DataTable();
                try
                {
                    using (MySqlDataAdapter da = new MySqlDataAdapter(query, conn))
                    {
                        if (!string.IsNullOrEmpty(nome))
                        {
                            da.SelectCommand.Parameters.AddWithValue("@nome", "%" + nome + "%");
                        }
                        da.Fill(dt);
                    }
                    gvUsuarios.DataSource = dt;
                    gvUsuarios.DataBind();
                }
                catch (Exception ex)
                {
                    lblMensagem.Text = "ERRO: " + ex.Message;
                }
            }
        }

        protected void gvUsuarios_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                DataRowView drv = e.Row.DataItem as DataRowView;
                if (drv == null) return;

                // MUDANÇA 6: Lógica atualizada para 'data_desligamento'
                if (drv["data_desligamento"] != DBNull.Value)
                {
                    e.Row.CssClass = "desligado-row"; // Aplica CSS
                    // Esconde botões de ação se estiver desligado
                    LinkButton btnEditar = e.Row.FindControl("btnEditar") as LinkButton;
                    LinkButton btnDesligar = e.Row.FindControl("btnDesligar") as LinkButton;
                    if (btnEditar != null) btnEditar.Visible = false;
                    if (btnDesligar != null) btnDesligar.Visible = false;
                }

                // MUDANÇA 7: Ícone de estrela para "Administrador"
                Literal litIcone = e.Row.FindControl("litIcone") as Literal;
                string funcao = drv["funcao"].ToString();
                if (litIcone != null && funcao.Equals("Administrador", StringComparison.OrdinalIgnoreCase))
                {
                    litIcone.Text = "<i class='fas fa-star' style='color: #FFD700; margin-right: 5px;' title='Função Administrador'></i>";
                }

                // MUDANÇA 8: Aplicar estilo ao Status
                Label lblStatus = e.Row.FindControl("lblStatus") as Label;
                string status = drv["status"].ToString();
                if (lblStatus != null)
                {
                    if (status.Equals("Pendente", StringComparison.OrdinalIgnoreCase))
                    {
                        lblStatus.CssClass = "status-pendente";
                        lblStatus.ToolTip = "Usuário pré-cadastrado, ainda não criou a senha.";
                    }
                    else if (status.Equals("Ativo", StringComparison.OrdinalIgnoreCase))
                    {
                        lblStatus.CssClass = "status-ativo";
                    }
                }
            }
        }

        // --- Eventos de Edição (Observação) ---

        protected void gvUsuarios_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvUsuarios.EditIndex = e.NewEditIndex;
            CarregarUsuarios(txtPesquisar.Text.Trim());
        }

        protected void gvUsuarios_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvUsuarios.EditIndex = -1;
            CarregarUsuarios(txtPesquisar.Text.Trim());
        }

        protected void gvUsuarios_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int usuarioId = Convert.ToInt32(gvUsuarios.DataKeys[e.RowIndex].Value);
            TextBox txtObservacoes = gvUsuarios.Rows[e.RowIndex].FindControl("txtObservacoes") as TextBox;

            if (txtObservacoes != null)
            {
                // MUDANÇA 9: Query de update para 'funcionario'
                string updateQuery = "UPDATE funcionario SET observacoes = @obs WHERE id = @id";
                ExecutarUpdate(updateQuery, usuarioId, new MySqlParameter("@obs", txtObservacoes.Text));
            }

            gvUsuarios.EditIndex = -1;
            CarregarUsuarios(txtPesquisar.Text.Trim());
        }

        // --- Evento de Ação (Desligamento) ---

        // MUDANÇA 10: Lógica de Comando atualizada para Desligamento
        protected void gvUsuarios_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "AbrirDesligamento")
            {
                GridViewRow row = (GridViewRow)(((Control)e.CommandSource).NamingContainer);
                Panel pnlDesligamento = row.FindControl("pnlDesligamento") as Panel;
                if (pnlDesligamento != null)
                {
                    pnlDesligamento.Visible = true;
                }
            }
            else if (e.CommandName == "SalvarDesligamento")
            {
                GridViewRow row = (GridViewRow)(((Control)e.CommandSource).NamingContainer);
                TextBox txtDataDesligamento = row.FindControl("txtDataDesligamento") as TextBox;
                int usuarioId = Convert.ToInt32(e.CommandArgument);

                if (txtDataDesligamento != null && !string.IsNullOrEmpty(txtDataDesligamento.Text))
                {
                    if (DateTime.TryParse(txtDataDesligamento.Text, out DateTime data))
                    {
                        string updateQuery = "UPDATE funcionario SET data_desligamento = @data WHERE id = @id";
                        ExecutarUpdate(updateQuery, usuarioId, new MySqlParameter("@data", data));
                    }
                }
            }
        }

        // --- Métodos de Ajuda (Helper) ---

        private void ExecutarUpdate(string query, int usuarioId, params MySqlParameter[] parameters)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", usuarioId);
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    cmd.ExecuteNonQuery();
                }
            }
            CarregarUsuarios(txtPesquisar.Text.Trim());
        }

        protected void btnPesquisar_Click(object sender, EventArgs e) => CarregarUsuarios(txtPesquisar.Text.Trim());

        protected void Logout_Click(object sender, EventArgs e)
        {
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }
    }
}