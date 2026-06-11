using MySql.Data.MySqlClient;
using System;
using System.Configuration;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Linq; // Adicionado para IsDigit

// MUDANÇA 1: Namespace e Classe atualizados
namespace SCEF.sgi
{
    public partial class Operacao : System.Web.UI.Page
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["SCEF_DB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                AjustarLinkVoltar();
                CarregarDadosIniciais();
            }

            // --- CORREÇÃO AQUI ---
            // Garante que os validadores dinâmicos tenham o estado Enabled correto
            // para a validação client-side E para a verificação inicial no PostBack.

            // Validador do Nome do Produto (habilita se o painel estiver visível)
            if (FindControl("pnlNovoProduto") is Panel pnl)
            {
                if (FindControl("rfvNomeProduto") is RequiredFieldValidator rfvNome)
                {
                    rfvNome.Enabled = pnl.Visible;
                }
            }

            // Validador da Data de Validade (habilita SOMENTE se 'Com Validade' estiver checado)
            if (FindControl("rbnComValidade") is RadioButton rbnComValidade)
            {
                if (FindControl("rfvDataValidade") is RequiredFieldValidator rfvData)
                {
                    rfvData.Enabled = rbnComValidade.Checked; // <<-- Linha que estava faltando/incorreta
                }
            }
        }


        /// <summary>
        /// Helper para exibir mensagens de sucesso (verde) ou erro (vermelho)
        /// </summary>
        private void MostrarMensagem(string mensagem, bool isError = true)
        {
            if (FindControl("lblMensagem") is Label lbl)
            {
                lbl.Text = mensagem;
                lbl.ForeColor = isError ? System.Drawing.Color.Red : System.Drawing.Color.Green;
            }
        }

        private void AjustarLinkVoltar()
        {
            if (Session["UserFuncao"] != null && FindControl("linkVoltar") is HtmlAnchor linkVoltar)
            {
                string funcao = Session["UserFuncao"].ToString();
                linkVoltar.HRef = funcao.Equals("Administrador", StringComparison.OrdinalIgnoreCase)
                    ? "InicioAdm.aspx"
                    : "InicioFunc.aspx";
            }
        }

        // --- MÉTODOS DE CARREGAMENTO ---
        private void CarregarDadosIniciais()
        {
            CarregarEstoque();
            CarregarAlertasDeVencimento();
            CarregarAlertasDeVencidos();
        }

        private void CarregarEstoque()
        {
            string query = @"
            SELECT 
                p.codigo_barras, p.nome, p.categoria, 
                COUNT(ei.id) AS quantidade, 
                MIN(ei.data_validade) AS proximo_vencimento,
                AVG(ei.preco) AS preco_medio
            FROM produtos p
            JOIN estoque_itens ei ON p.id = ei.produto_id
            WHERE ei.data_saida IS NULL
            GROUP BY p.codigo_barras, p.nome, p.categoria
            ORDER BY proximo_vencimento ASC;
            ";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    using (MySqlDataAdapter da = new MySqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        if (FindControl("gvEstoque") is GridView gv)
                        {
                            gv.DataSource = dt;
                            gv.DataBind();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MostrarMensagem("Erro ao carregar o estoque: " + ex.Message);
                }
            }
        }

        protected void gvEstoque_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                DataRowView drv = e.Row.DataItem as DataRowView;
                if (drv == null) return;

                string categoria = drv["categoria"].ToString();
                if (e.Row.FindControl("litIcone") is Literal litIcone)
                {
                    switch (categoria)
                    {
                        case "Analgésico":
                            e.Row.BackColor = System.Drawing.ColorTranslator.FromHtml("#FDF5E6");
                            litIcone.Text = "<i class='fas fa-pills' title='Analgésico' style='margin-right: 8px; color: #E67E22;'></i>";
                            break;
                        case "Antibiótico":
                            e.Row.BackColor = System.Drawing.ColorTranslator.FromHtml("#FAF0E6");
                            litIcone.Text = "<i class='fas fa-capsules' title='Antibiótico' style='margin-right: 8px; color: #C0392B;'></i>";
                            break;
                        case "Anti-inflamatório":
                            e.Row.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFF0");
                            litIcone.Text = "<i class='fas fa-tablets' title='Anti-inflamatório' style='margin-right: 8px; color: #2980B9;'></i>";
                            break;
                        case "Higiene":
                            e.Row.BackColor = System.Drawing.ColorTranslator.FromHtml("#F0FFFF");
                            litIcone.Text = "<i class='fas fa-soap' title='Higiene' style='margin-right: 8px; color: #1ABC9C;'></i>";
                            break;
                        case "Cosmético":
                            e.Row.BackColor = System.Drawing.ColorTranslator.FromHtml("#F5F5DC");
                            litIcone.Text = "<i class='fas fa-paint-brush' title='Cosmético' style='margin-right: 8px; color: #8E44AD;'></i>";
                            break;
                        default: // Outro
                            litIcone.Text = "<i class='fas fa-box' title='Outro' style='margin-right: 8px; color: #7F8C8D;'></i>";
                            break;
                       

                    }
                }
            }
        }

        protected void gvEstoque_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Selecionar")
            {
                string codigoBarras = e.CommandArgument.ToString();
                if (FindControl("txtCodigoBarras") is TextBox txt)
                {
                    txt.Text = codigoBarras;
                }

                MostrarMensagem("Produto selecionado. Para confirmar a retirada, clique em 'Dar Saída'.", false);

                if (FindControl("pnlNovoProduto") is Panel pnl)
                {
                    pnl.Visible = false;
                }

                if (FindControl("btnDarSaida") is Button btn)
                {
                    btn.Focus();
                }
            }
        }

        private void CarregarAlertasDeVencimento()
        {
            string query = @"
            SELECT p.nome, ei.data_validade 
            FROM estoque_itens ei
            JOIN produtos p ON ei.produto_id = p.id
            WHERE ei.data_saida IS NULL 
              AND ei.data_validade BETWEEN CURDATE() AND DATE_ADD(CURDATE(), INTERVAL 30 DAY)
            ORDER BY ei.data_validade ASC;";

            var divAlertas = (HtmlGenericControl)FindControl("divAlertas");
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        StringBuilder alertasHtml = new StringBuilder();
                        if (reader.HasRows)
                        {
                            alertasHtml.Append("<ul>");
                            while (reader.Read())
                            {
                                alertasHtml.Append($"<li><strong>{reader["nome"]}</strong> vence em: {Convert.ToDateTime(reader["data_validade"]):dd/MM/yyyy}</li>");
                            }
                            alertasHtml.Append("</ul>");
                        }
                        else
                        {
                            alertasHtml.Append("<p>Nenhum produto com vencimento nos próximos 30 dias.</p>");
                        }
                        divAlertas.InnerHtml = alertasHtml.ToString();
                    }
                }
                catch (Exception)
                {
                    divAlertas.InnerHtml = "<p>Erro ao carregar alertas.</p>";
                }
            }
        }

        private void CarregarAlertasDeVencidos()
        {
            string query = @"
            SELECT p.nome, ei.data_validade 
            FROM estoque_itens ei
            JOIN produtos p ON ei.produto_id = p.id
            WHERE ei.data_saida IS NULL AND ei.data_validade < CURDATE()
            ORDER BY ei.data_validade ASC;";

            var divAlertasVencidos = (HtmlGenericControl)FindControl("divAlertasVencidos");
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        StringBuilder alertasHtml = new StringBuilder();
                        if (reader.HasRows)
                        {
                            alertasHtml.Append("<h4>Produtos Já Vencidos no Estoque (Remoção Imediata Recomendada):</h4><ul>");
                            while (reader.Read())
                            {
                                alertasHtml.Append($"<li><strong>{reader["nome"]}</strong> venceu em: {Convert.ToDateTime(reader["data_validade"]):dd/MM/yyyy}</li>");
                            }
                            alertasHtml.Append("</ul>");
                        }
                        else
                        {
                            alertasHtml.Append("<p>Ótimo! Nenhum produto vencido encontrado no estoque.</p>");
                        }
                        divAlertasVencidos.InnerHtml = alertasHtml.ToString();
                    }
                }
                catch (Exception) { divAlertasVencidos.InnerHtml = "<p>Erro ao carregar alertas.</p>"; }
            }
        }

        // --- MÉTODOS DE INTERATIVIDADE ---

        protected void txtCodigoBarras_TextChanged(object sender, EventArgs e)
        {
            var txtCodigoBarras = (TextBox)FindControl("txtCodigoBarras");
            var pnlNovoProduto = (Panel)FindControl("pnlNovoProduto");
            var txtNomeProduto = (TextBox)FindControl("txtNomeProduto");

            string codigoBarras = txtCodigoBarras.Text.Trim();
            if (string.IsNullOrEmpty(codigoBarras)) return;

            string query = "SELECT id FROM produtos WHERE codigo_barras = @codigo";
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@codigo", codigoBarras);
                        object result = cmd.ExecuteScalar();

                        if (result == null)
                        {
                            pnlNovoProduto.Visible = true;
                            ((RequiredFieldValidator)FindControl("rfvNomeProduto")).Enabled = true;
                            MostrarMensagem("Novo produto detectado. Por favor, preencha o nome, categoria, preço e validade.");
                            txtNomeProduto.Focus();
                        }
                        else
                        {
                            pnlNovoProduto.Visible = false;
                            ((RequiredFieldValidator)FindControl("rfvNomeProduto")).Enabled = false;
                            MostrarMensagem("");
                            ((TextBox)FindControl("txtPreco")).Focus();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MostrarMensagem("Erro ao verificar código de barras: " + ex.Message);
                }
            }
        }

        protected void btnDarEntrada_Click(object sender, EventArgs e)
        {
            // --- AJUSTE AQUI ---
            // Habilita/Desabilita os validadores dinâmicos ANTES da validação do grupo
            var rfvNomeProduto = (RequiredFieldValidator)FindControl("rfvNomeProduto");
            var rfvDataValidade = (RequiredFieldValidator)FindControl("rfvDataValidade");
            var pnlNovoProduto = (Panel)FindControl("pnlNovoProduto");
            var rbnComValidade = (RadioButton)FindControl("rbnComValidade");

            // Validação de Nulidade dos Controles Essenciais
            if (rfvNomeProduto == null || rfvDataValidade == null || pnlNovoProduto == null || rbnComValidade == null)
            {
                MostrarMensagem("ERRO CRÍTICO: Um ou mais controles de validação/painel não foram encontrados na página.");
                return;
            }

            // Habilita/desabilita validador de Nome do Produto (se painel visível)
            rfvNomeProduto.Enabled = pnlNovoProduto.Visible;

            // Habilita/desabilita validador de Data de Validade (SOMENTE se 'Com Validade' estiver checado)
            rfvDataValidade.Enabled = rbnComValidade.Checked;
            // --- FIM DO AJUSTE ---

            if (!Page.IsValid)
            {
                MostrarMensagem("Formulário incompleto ou inválido para Entrada. Verifique os campos.");
                return;
            }

            // --- Encontra controles e valida ---
            var txtCodigoBarras = (TextBox)FindControl("txtCodigoBarras");
            var txtPreco = (TextBox)FindControl("txtPreco");
            var txtDataValidade = (TextBox)FindControl("txtDataValidade");

            if (txtCodigoBarras == null || txtPreco == null || txtDataValidade == null)
            {
                MostrarMensagem("ERRO CRÍTICO: Controles de input não encontrados.");
                return;
            }

            string codigoBarras = txtCodigoBarras.Text.Trim();
            if (string.IsNullOrEmpty(codigoBarras))
            {
                MostrarMensagem("O código de barras é obrigatório para Entrada.");
                return;
            }

            DateTime? dataValidade = null;
            if (rbnComValidade.Checked)
            {
                if (!DateTime.TryParse(txtDataValidade.Text, out DateTime dtValidade))
                {
                    MostrarMensagem("Formato de data inválido.");
                    return;
                }
                dataValidade = dtValidade;

                if (dataValidade.Value < DateTime.Today)
                {
                    MostrarMensagem("Erro: Não é permitido cadastrar produtos que já estão vencidos.");
                    return;
                }
            }

            decimal preco;
            if (!decimal.TryParse(txtPreco.Text, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.GetCultureInfo("pt-BR"), out preco))
            {
                MostrarMensagem("Por favor, insira um preço válido (ex: 10,50).");
                return;
            }
            if (preco <= 0)
            {
                MostrarMensagem("O preço deve ser maior que zero.");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    int produtoId;

                    // --- Verificações de Nulidade DENTRO DO PAINEL ---
                    if (pnlNovoProduto.Visible)
                    {
                        var txtNomeProduto = (TextBox)FindControl("txtNomeProduto");
                        var ddlCategoria = (DropDownList)FindControl("ddlCategoria");

                        if (txtNomeProduto == null || ddlCategoria == null)
                        {
                            MostrarMensagem("ERRO CRÍTICO: Controles dentro do Painel de Novo Produto não encontrados.");
                            return;
                        }
                        // A validação de nome (RequiredFieldValidator) já foi feita pelo Page.IsValid
                        string nomeProduto = txtNomeProduto.Text.Trim();
                        string categoria = ddlCategoria.SelectedValue;

                        string insertProdutoQuery = "INSERT INTO produtos (codigo_barras, nome, categoria) VALUES (@codigo, @nome, @categoria); SELECT LAST_INSERT_ID();";
                        using (MySqlCommand cmd = new MySqlCommand(insertProdutoQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@codigo", codigoBarras);
                            cmd.Parameters.AddWithValue("@nome", nomeProduto);
                            cmd.Parameters.AddWithValue("@categoria", categoria);
                            // Adiciona verificação para ExecuteScalar não ser nulo antes de converter
                            object resultId = cmd.ExecuteScalar();
                            if (resultId == null || resultId == DBNull.Value)
                            {
                                MostrarMensagem("ERRO: Falha ao inserir novo produto no banco.");
                                return;
                            }
                            produtoId = Convert.ToInt32(resultId);
                        }
                    }
                    else // Produto existente
                    {
                        string selectProdutoQuery = "SELECT id FROM produtos WHERE codigo_barras = @codigo";
                        using (MySqlCommand cmd = new MySqlCommand(selectProdutoQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@codigo", codigoBarras);
                            object result = cmd.ExecuteScalar();
                            if (result == null || result == DBNull.Value)
                            {
                                MostrarMensagem("Erro: Produto existente não encontrado (código inválido?). O Painel de Novo Produto deveria estar visível?");
                                // Forçar a exibição do painel ou limpar o código de barras pode ser uma opção aqui
                                // pnlNovoProduto.Visible = true;
                                // txtCodigoBarras.Text = "";
                                return;
                            }
                            produtoId = Convert.ToInt32(result);
                        }
                    }

                    // --- Continua com a inserção em estoque_itens ---
                    string insertEstoqueQuery = "INSERT INTO estoque_itens (produto_id, data_validade, preco) VALUES (@produto_id, @data_validade, @preco); SELECT LAST_INSERT_ID();";
                    int itemId;
                    using (MySqlCommand cmd = new MySqlCommand(insertEstoqueQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@produto_id", produtoId);
                        cmd.Parameters.AddWithValue("@data_validade", (object)dataValidade ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@preco", preco);
                        // Adiciona verificação para ExecuteScalar não ser nulo antes de converter
                        object resultItemId = cmd.ExecuteScalar();
                        if (resultItemId == null || resultItemId == DBNull.Value)
                        {
                            MostrarMensagem("ERRO: Falha ao inserir item no estoque.");
                            return;
                        }
                        itemId = Convert.ToInt32(resultItemId);
                    }

                    RegistrarMovimentacao(itemId, "Entrada", (int)Session["UserId"], conn);

                    MostrarMensagem("Entrada registrada com sucesso!", false);
                    LimparFormulario();
                    CarregarDadosIniciais();
                }
                catch (Exception ex)
                {
                    // Mostra a mensagem de erro específica da exceção
                    MostrarMensagem($"ERRO AO DAR ENTRADA: {ex.GetType().Name} - {ex.Message}");
                    // Para depuração mais detalhada, você pode logar ex.ToString() que inclui o StackTrace
                    // System.Diagnostics.Debug.WriteLine(ex.ToString());
                }
            }
        }


        protected void btnDarSaida_Click(object sender, EventArgs e)
        {
            // REMOVIDO: Desativação manual de validadores
            // REMOVIDO: Page.Validate()

            // A validação do grupo "Saida" ocorrerá automaticamente aqui (verificando rfvCodigoBarrasSaida)
            if (!Page.IsValid)
            {
                // Se Page.IsValid for false, significa que o rfvCodigoBarrasSaida (do grupo Saida) falhou.
                // A mensagem de erro do próprio validador será exibida.
                // Podemos adicionar uma mensagem genérica aqui se quisermos, mas a do validador é mais específica.
                // MostrarMensagem("Verifique os campos obrigatórios para Saída.");
                return;
            }

            // Se chegou aqui, a validação do grupo "Saida" passou (Código de Barras está preenchido).
            var txtCodigoBarras = (TextBox)FindControl("txtCodigoBarras");
            string codigoBarras = txtCodigoBarras.Text.Trim();

            // A lógica FEFO e de atualização continua a mesma...
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string findItemQuery = @"
                SELECT ei.id
                FROM estoque_itens ei
                JOIN produtos p ON ei.produto_id = p.id
                WHERE p.codigo_barras = @codigo AND ei.data_saida IS NULL
                ORDER BY
                    CASE WHEN ei.data_validade IS NULL THEN 1 ELSE 0 END,
                    ei.data_validade ASC,
                    ei.data_entrada ASC
                LIMIT 1;
            ";
                    int? itemId = null;
                    using (MySqlCommand cmd = new MySqlCommand(findItemQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@codigo", codigoBarras);
                        object result = cmd.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            itemId = Convert.ToInt32(result);
                        }
                    }

                    if (itemId.HasValue)
                    {
                        string updateEstoqueQuery = "UPDATE estoque_itens SET data_saida = NOW() WHERE id = @item_id";
                        using (MySqlCommand cmd = new MySqlCommand(updateEstoqueQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@item_id", itemId.Value);
                            int rowsAffected = cmd.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                RegistrarMovimentacao(itemId.Value, "Saída", (int)Session["UserId"], conn);
                                MostrarMensagem("Saída registrada com sucesso!", false);
                                LimparFormulario();
                                CarregarDadosIniciais();
                            }
                            else
                            {
                                MostrarMensagem("ERRO AO ATUALIZAR ESTOQUE: Nenhuma linha afetada.");
                            }
                        }
                    }
                    else
                    {
                        MostrarMensagem("Produto não encontrado no estoque ou sem unidades disponíveis.");
                    }
                }
                catch (Exception ex)
                {
                    MostrarMensagem($"ERRO EXCEÇÃO AO DAR SAÍDA: {ex.Message}");
                }
            }
        }

        // --- MÉTODOS DE AJUDA ---

        private void RegistrarMovimentacao(int itemId, string tipo, int usuarioId, MySqlConnection conn)
        {
            // Este método é chamado internamente, então não precisa de FindControl
            string query = "INSERT INTO movimentacoes (item_id, tipo_movimento, usuario_id) VALUES (@item_id, @tipo, @usuario_id)";
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@item_id", itemId);
                cmd.Parameters.AddWithValue("@tipo", tipo);
                cmd.Parameters.AddWithValue("@usuario_id", usuarioId);
                cmd.ExecuteNonQuery();
            }
        }

        private void LimparFormulario()
        {
            ((TextBox)FindControl("txtCodigoBarras")).Text = string.Empty;
            ((TextBox)FindControl("txtDataValidade")).Text = string.Empty;
            ((TextBox)FindControl("txtPreco")).Text = string.Empty;
            ((Panel)FindControl("pnlNovoProduto")).Visible = false;
            ((TextBox)FindControl("txtNomeProduto")).Text = string.Empty;
            ((DropDownList)FindControl("ddlCategoria")).SelectedIndex = 0;
            ((RadioButton)FindControl("rbnComValidade")).Checked = true;
            ((RadioButton)FindControl("rbnValidadeIndefinida")).Checked = false;
        }

        protected void Logout_Click(object sender, EventArgs e)
        {
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }
    }
}