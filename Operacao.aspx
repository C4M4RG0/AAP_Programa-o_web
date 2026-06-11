<%-- MUDANÇA 1: Namespace e classe atualizados --%>
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Operacao.aspx.cs" Inherits="SCEF.sgi.Operacao" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <%-- MUDANÇA 2: Título da página --%>
    <title>Operação de Estoque - SCEF</title>
    <link rel="stylesheet" href="../css/estilo.css"/>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/5.15.4/css/all.min.css" />
    <link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Material+Symbols+Outlined:opsz,wght,FILL,GRAD@20..48,100..700,0..1,-50..200" />
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script> <%-- JQuery é necessário para o script --%>
    
    <style>
        /* Seus estilos originais (sem alteração) */
        .gridview { width: 100%; border-collapse: collapse; margin-top: 20px; }
        .gridview th, .gridview td { padding: 10px; border: 1px solid #ddd; text-align: left; }
        .gridview th { background-color: #1f2fbf; color: white; }
        .input-group { margin: 15px 0; }
        .input-group label { display: block; margin-bottom: 5px; font-weight: bold; }
        .input-group input[type="text"], .input-group input[type="date"], .input-group input[type="number"], .input-group select { width: 300px; padding: 8px; font-size: 16px; }
        .btn-acao { padding: 10px 20px; font-size: 16px; cursor: pointer; border: none; border-radius: 5px; color: white; }
        .btn-entrada { background-color: #28a745; } /* Verde */
        .btn-saida { background-color: #dc3545; } /* Vermelho */
        .alerta-vencimento { background-color: #f0e68c; color: #856404; padding: 15px; border-radius: 5px; margin-bottom: 20px; }
        .alerta-vencido { background-color: #f8d7da; color: #69010a; padding: 15px; border-radius: 5px; border: 1px solid #f5c6cb; }
        a.product-link { color: inherit; text-decoration: none; cursor: pointer; }
        a.product-link:hover { text-decoration: underline; }
        .radio-group label { margin-right: 15px; } /* Estilo para os radio buttons */
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <header>
            <div class="cabecalho">
                <%-- MUDANÇA 3: Título e link de "Voltar" (o link é definido no C#) --%>
                <div class="esquerda"><h1>Operação de Estoque</h1></div>
                <div class="direita">
                    <a id="linkVoltar" runat="server" href="InicioAdm.aspx"><span class="material-symbols-outlined">arrow_back</span></a>
                    <asp:LinkButton ID="btnLogout" runat="server" OnClick="Logout_Click" CssClass="logout-button"><span class="material-symbols-outlined">logout</span></asp:LinkButton>
                </div>
            </div>
        </header>

        <div class="container">
            <div class="history">
                <h2 style="color: darkblue">Registrar Movimentação</h2>
                <p>Posicione o cursor no campo 'Código de Barras' para usar o leitor.</p>
           
                
                <div class="input-group">
                    <label style=" color:darkslateblue">Código de Barras:</label>
                    <asp:TextBox ID="txtCodigoBarras" runat="server" OnTextChanged="txtCodigoBarras_TextChanged" AutoPostBack="true"></asp:TextBox>
                </div>

               
               <%-- Painel que aparece quando um novo produto é lido --%>
               
                <asp:Panel ID="pnlNovoProduto" runat="server" Visible="false">
                    <h4 style="color: Navy">Novo Produto Detectado!</h4>
                    <p style=" color: royalblue">Por favor, preencha as informações deste item:</p>
                    <div class="input-group">
                        <label style="color: darkslateblue">Nome do Produto:</label>
                        <asp:TextBox ID="txtNomeProduto" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvNomeProduto" runat="server" ControlToValidate="txtNomeProduto" ErrorMessage="Nome é obrigatório." ForeColor="darkRed" Display="Dynamic" Enabled="false" ValidationGroup="Entrada" />
                    </div>
                   
                    <div class="input-group">
                        <label>Categoria:</label>
                        <%-- MUDANÇA 4: Categorias atualizadas --%>
                        <asp:DropDownList ID="ddlCategoria" runat="server">
                            <asp:ListItem>Analgésico</asp:ListItem>
                            <asp:ListItem>Anti-inflamatório</asp:ListItem>
                            <asp:ListItem>Antibiótico</asp:ListItem>
                            <asp:ListItem>Cosmético</asp:ListItem>
                            <asp:ListItem>Higiene</asp:ListItem>
                            <asp:ListItem>Outro</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </asp:Panel>
                
                <%-- MUDANÇA 5: Novo campo de Preço --%>
                <div class="input-group">
                    <label style=" color: darkslateblue">Preço (R$):</label>
                    <asp:TextBox ID="txtPreco" runat="server" TextMode="Number" step="0.01"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvPreco" runat="server" ControlToValidate="txtPreco" ErrorMessage="Preço é obrigatório." ForeColor="darkRed" Display="Dynamic" ValidationGroup="Entrada" />
                </div>

                <%-- MUDANÇA 6: Novos campos de Validade --%>
                
                <div class="input-group">
                    <div class="radio-group">
                       <label><asp:RadioButton ID="rbnComValidade" runat="server" Text="Com Validade" GroupName="Validade" Checked="true" CssClass="radio-button-style"/></label> 
                        <label><asp:RadioButton ID="rbnValidadeIndefinida" runat="server" Text="Validade Indefinida" GroupName="Validade" cssClass="radio-button-style" /></label>
                    </div>
                </div>
                     
                
                <div class="input-group" id="divDataValidade">
                    <label>Data de Validade:</label>
                    <asp:TextBox ID="txtDataValidade" runat="server" TextMode="Date"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvDataValidade" runat="server" ControlToValidate="txtDataValidade" ErrorMessage="Data é obrigatória." ForeColor="Red" Display="Dynamic" ValidationGroup="Entrada"/>
                </div>
                <asp:RequiredFieldValidator ID="rfvCodigoBarrasSaida" runat="server"
    ControlToValidate="txtCodigoBarras" Enabled="false" 
    ErrorMessage="Código de Barras é obrigatório para Saída." ForeColor="darkRed" Display="Dynamic"
    ValidationGroup="Saida" /> 
                    

                <asp:Button ID="btnDarEntrada" runat="server" Text="Dar Entrada" OnClick="btnDarEntrada_Click" cssClass="btn-acao btn-entrada" ValidationGroup="Entrada" />
                <asp:Button ID="btnDarSaida" runat="server" Text="Dar Saída" OnClick="btnDarSaida_Click" cssClass="btn-acao btn-saida" ValidationGroup="Saida" />
                <br /><br />
                <asp:Label ID="lblMensagem" runat="server" ForeColor="Red" Font-Bold="true"></asp:Label>
            </div>
       

        <div class="container">
            <div class="history">
                <%-- MUDANÇA 7: Título do alerta atualizado --%>
                <h2><i class="fas fa-exclamation-triangle"></i> Alertas de Vencimento (Próximos 30 dias)</h2>
                <div id="divAlertas" runat="server" class="alerta-vencimento">
                    <%-- Alertas de vencimento (30 dias) --%>
                </div>
                <div id="divAlertasVencidos" runat="server" class="alerta-vencido" style="margin-top: 15px;">
                    <%-- Alertas de vencidos (hoje) --%>
                </div>
            </div>
        </div>

        <div class="container">
            <div class="history">
                <h2 style="color: darkblue"><i class="fas fa-box"></i> Estoque Atual (Agrupado por Produto)</h2>
                <asp:GridView ID="gvEstoque" runat="server" CssClass="gridview" AutoGenerateColumns="False"
                    OnRowDataBound="gvEstoque_RowDataBound" OnRowCommand="gvEstoque_RowCommand">
                    <Columns>
                        <asp:TemplateField HeaderText="Produto">
                            <ItemTemplate>
                                <asp:Literal ID="litIcone" runat="server" /> 
                                <asp:LinkButton ID="lnkSelecionar" runat="server" 
                                        Text='<%# Eval("nome") %>' 
                                        CommandName="Selecionar" 
                                        CommandArgument='<%# Eval("codigo_barras") %>'
                                        CssClass="product-link" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="categoria" HeaderText="Categoria" />
                        <%-- MUDANÇA 8: Nova coluna de Preço Médio --%>
                        <asp:BoundField DataField="preco_medio" HeaderText="Preço Médio" DataFormatString="{0:C2}" />
                        <asp:BoundField DataField="quantidade" HeaderText="Quantidade" />
                        <asp:BoundField DataField="proximo_vencimento" HeaderText="Próximo Vencimento" DataFormatString="{0:dd/MM/yyyy}" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
        
        <%-- MUDANÇA 9: Seção de Cestas Básicas REMOVIDA --%>
    </form>
    
    <%-- MUDANÇA 10: Script para os radio buttons de validade --%>
    <script type="text/javascript">
        $(document).ready(function () {
            // Função para alternar a visibilidade do campo de data
            function toggleValidade() {
                if ($('#<%= rbnValidadeIndefinida.ClientID %>').is(':checked')) {
                    $('#divDataValidade').hide();
                    // Desabilita o validador da data
                    if (typeof (Page_ClientValidate) == 'function') {
                        ValidatorEnable($('#<%= rfvDataValidade.ClientID %>')[0], false);
                    }
                } else {
                    $('#divDataValidade').show();
                    // Habilita o validador da data
                    if (typeof (Page_ClientValidate) == 'function') {
                        ValidatorEnable($('#<%= rfvDataValidade.ClientID %>')[0], true);
                    }
                }
            }

            // Chama a função no carregamento da página
            toggleValidade();

            // Chama a função toda vez que um radio button for clicado
            $('#<%= rbnComValidade.ClientID %>, #<%= rbnValidadeIndefinida.ClientID %>').change(toggleValidade);
        });
    </script>
</body>
</html>