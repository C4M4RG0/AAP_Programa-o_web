<%-- MUDANÇA 1: Namespace, classe e título atualizados --%>
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="RelatorioFunc.aspx.cs" Inherits="SCEF.sgi.RelatorioFunc" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Relatório de Funcionários</title>
    <link rel="stylesheet" href="../css/estilo.css"/>
    <link rel="stylesheet" href="../css/media.css"/>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/5.15.4/css/all.min.css" />
    <link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Material+Symbols+Outlined:opsz,wght,FILL,GRAD@20..48,100..700,0..1,-50..200" />
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/3.5.1/jquery.min.js"></script>

    <style>
        /* Seus estilos originais, com a MUDANÇA 2 */
        .container { width: 90%; max-width: 1200px; }
        .gridview { width: 100%; border-collapse: collapse; margin-top: 20px; }
        .gridview th, .gridview td { padding: 10px; border: 1px solid #ddd; text-align: left; vertical-align: middle; }
        .gridview th { background-color: #1f2fbf; color: white; }
        
        /* MUDANÇA 2: Renomeado de .falecido-row para .desligado-row */
        .desligado-row td {
            background-color: #f2f2f2 !important;
            color: #999 !important;
        }
        .action-icons a { color: #1f2fbf; margin: 0 5px; cursor: pointer; font-size: 1.1em; }
        .edit-textbox { width: 95%; padding: 5px; }
        .gridview th:last-child, .gridview td:last-child { min-width: 200px; }
        .history { overflow-x: auto; }
        
        /* Estilo para o status "Pendente" */
        .status-pendente {
            color: #ff9844; /* Laranja */
            font-weight: bold;
        }
        /* Estilo para o status "Ativo" */
        .status-ativo {
            color: #2ECC71; /* Verde */
            font-weight: bold;
        }

        
}

    </style>
</head>
<body>
    <form id="form1" runat="server">
        <header>
            <div class="cabecalho">
                <div class="esquerda">
                    <%-- MUDANÇA 3: Título da página --%>
                    <h1>Relatório de Funcionários</h1>
                </div>
                <div class="direita">
                    <%-- MUDANÇA 4: Link de "Voltar" --%>
                    <a href="InicioAdm.aspx">
                        <span class="material-symbols-outlined">arrow_back</span>
                    </a>
                    <asp:LinkButton ID="btnLogout" runat="server" OnClick="Logout_Click" CssClass="logout-button">
                        <span class="material-symbols-outlined">logout</span>
                    </asp:LinkButton>
                </div>
            </div>
        </header>

        <div class="container">
            <div class="history">
                <h2>Pesquisar Funcionários</h2>
                <div class="search-container">
                    <asp:TextBox ID="txtPesquisar" runat="server" placeholder="Pesquisar por nome..."></asp:TextBox>
                    <asp:Button CssClass="btnPesquisar" ID="btnPesquisar" runat="server" Text="Pesquisar" OnClick="btnPesquisar_Click" />
                </div>
                
                <asp:Label ID="lblMensagem" runat="server" ForeColor="Red" Font-Bold="true"></asp:Label>
                
                <%-- MUDANÇA 5: GridView atualizado para 'funcionario' --%>
                <asp:GridView ID="gvUsuarios" runat="server" AutoGenerateColumns="False" CssClass="gridview"
                    DataKeyNames="id"
                    OnRowEditing="gvUsuarios_RowEditing"
                    OnRowUpdating="gvUsuarios_RowUpdating"
                    OnRowCancelingEdit="gvUsuarios_RowCancelingEdit"
                    OnRowCommand="gvUsuarios_RowCommand"
                    OnRowDataBound="gvUsuarios_RowDataBound" > 
                    <Columns>
                        <asp:BoundField DataField="nome" HeaderText="Nome" ReadOnly="True" />
                        
                        <asp:TemplateField HeaderText="Função">
                            <ItemTemplate>
                                <asp:Literal ID="litIcone" runat="server" /> <%-- Ícone de estrela para Admin --%>
                                <asp:Label ID="lblFuncao" runat="server" Text='<%# Eval("funcao") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <%-- MUDANÇA 6: Coluna "Status" Adicionada --%>
                        <asp:TemplateField HeaderText="Status Cadastral">
                            <ItemTemplate>
                                <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("status") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="cpf" HeaderText="CPF" ReadOnly="True" />
                        <asp:BoundField DataField="email" HeaderText="Email" ReadOnly="True" />
                        <%-- MUDANÇA 7: Coluna "Telefone" Adicionada --%>
                        <asp:BoundField DataField="telefone" HeaderText="Telefone" ReadOnly="True" />
                        
                        <%-- MUDANÇA 8: Coluna "Cargo Ministerial" Removida --%>

                        <%-- MUDANÇA 9: Coluna "data_uniao" renomeada para "data_admissao" --%>
                        <asp:BoundField DataField="data_admissao" HeaderText="Data de Admissão" DataFormatString="{0:dd/MM/yyyy}" ReadOnly="True" />
                        
                        <%-- MUDANÇA 10: Coluna "data_falecimento" renomeada para "data_desligamento" --%>
                        <asp:BoundField DataField="data_desligamento" HeaderText="Data de Desligamento" DataFormatString="{0:dd/MM/yyyy}" ReadOnly="True" NullDisplayText="" />

                        <asp:TemplateField HeaderText="Observações">
                            <ItemTemplate>
                                <%# Eval("observacoes") %>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="txtObservacoes" runat="server" Text='<%# Bind("observacoes") %>' TextMode="MultiLine" Rows="3" CssClass="edit-textbox"></asp:TextBox>
                            </EditItemTemplate>
                        </asp:TemplateField>
                        
                        <%-- MUDANÇA 11: Lógica de Ações atualizada --%>
                        <asp:TemplateField HeaderText="Ações">
                            <ItemTemplate>
                                <span class="action-icons">
                                    <asp:LinkButton ID="btnEditar" runat="server" CommandName="Edit" ToolTip="Editar Observação"><i class="fas fa-pencil-alt"></i></asp:LinkButton>
                                    <%-- Ícone, CommandName e ToolTip atualizados --%>
                                    <asp:LinkButton ID="btnDesligar" runat="server" CommandName="AbrirDesligamento" CommandArgument='<%# Eval("id") %>' ToolTip="Marcar como Desligado"><i class="fas fa-user-slash"></i></asp:LinkButton>
                                </span>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:LinkButton ID="btnSalvar" runat="server" CommandName="Update" ToolTip="Salvar"><i class="fas fa-check"></i></asp:LinkButton>
                                <asp:LinkButton ID="btnCancelar" runat="server" CommandName="Cancel" ToolTip="Cancelar"><i class="fas fa-ban"></i></asp:LinkButton>
                            </EditItemTemplate>
                        </asp:TemplateField>

                        <%-- MUDANÇA 12: Painel de Desligamento atualizado --%>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Panel ID="pnlDesligamento" runat="server" Visible="false" CssClass="falecimento-panel"> 
                                    <asp:TextBox ID="txtDataDesligamento" runat="server" TextMode="Date" CssClass="edit-textbox"></asp:TextBox>
                                    <asp:LinkButton ID="btnSalvarDesligamento" runat="server" CommandName="SalvarDesligamento" CommandArgument='<%# Eval("id") %>' ToolTip="Salvar Data"><i class="fas fa-check"></i></asp:LinkButton>
                                    <asp:LinkButton ID="btnCancelarDesligamento" runat="server" ToolTip="Cancelar"
                                        OnClientClick="$(this).closest('.falecimento-panel').hide(); return false;">
                                        <i class="fas fa-ban"></i>
                                    </asp:LinkButton>  
                                </asp:Panel>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <EmptyDataTemplate>
                        Nenhum funcionário encontrado.
                    </EmptyDataTemplate>
                </asp:GridView>
            </div>
        </div>
    </form>
</body>
</html>