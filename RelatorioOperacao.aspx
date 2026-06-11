<%-- MUDANÇA 1: Namespace, classe e título atualizados --%>
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="RelatorioOperacao.aspx.cs" Inherits="SCEF.sgi.RelatorioOperacao" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Relatório de Operações - SCEF</title>
    <link rel="stylesheet" href="../css/estilo.css"/>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/5.15.4/css/all.min.css" />
    <link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Material+Symbols+Outlined:opsz,wght,FILL,GRAD@20..48,100..700,0..1,-50..200" />
    <style>
        /* Seus estilos originais (sem alteração) */
        .gridview { width: 100%; border-collapse: collapse; margin-top: 20px; }
        .gridview th, .gridview td { padding: 10px; border: 1px solid #ddd; text-align: left; }
        .gridview th { background-color: #1f2fbf; color: white; }
        .summary-cards { display: flex; gap: 20px; margin-bottom: 30px; }
        .summary-card { flex: 1; background-color: #f8f9fa; border: 1px solid #dee2e6; border-radius: 8px; padding: 20px; text-align: center; }
        .summary-card h3 { margin-top: 0; color: #1f2fbf; }
        .summary-card .value { font-size: 2em; font-weight: bold; }
        .filters { margin-bottom: 20px; display: flex; align-items: center; gap: 15px; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <header>
             <div class="cabecalho">
                 <%-- MUDANÇA 2: Título e link de "Voltar" atualizados --%>
                <div class="esquerda"><h1>Relatório de Operações</h1></div>
                <div class="direita">
                    <a href="InicioAdm.aspx"><span class="material-symbols-outlined">arrow_back</span></a>
                    <asp:LinkButton ID="btnLogout" runat="server" OnClick="Logout_Click" CssClass="logout-button"><span class="material-symbols-outlined">logout</span></asp:LinkButton>
                </div>
            </div>
        </header>

        <div class="container">
            <div class="history">
                <h2>Resumo do Período</h2>
                <div class="filters">
                    <label>Mês:</label>
                    <asp:DropDownList ID="ddlMes" runat="server" AutoPostBack="true" OnSelectedIndexChanged="Filtro_Changed"></asp:DropDownList>
                    <label>Ano:</label>
                    <asp:DropDownList ID="ddlAno" runat="server" AutoPostBack="true" OnSelectedIndexChanged="Filtro_Changed"></asp:DropDownList>
                </div>

                <%-- MUDANÇA 3: Cards de Resumo atualizados para o SCEF --%>
                <div class="summary-cards">
                    <div class="summary-card">
                        <h3>Valor Total de Entradas</h3>
                        <asp:Label ID="lblValorEntradas" runat="server" CssClass="value">R$ 0,00</asp:Label>
                    </div>
                    <div class="summary-card">
                        <h3>Valor Total de Saídas</h3>
                        <asp:Label ID="lblValorSaidas" runat="server" CssClass="value">R$ 0,00</asp:Label>
                    </div>
                    <div class="summary-card">
                        <h3>Total de Itens Movimentados</h3>
                        <asp:Label ID="lblTotalItens" runat="server" CssClass="value">0</asp:Label>
                    </div>
                </div>
            </div>
        </div>

        <div class="container">
            <div class="history" style="overflow-x: auto;">
                <h2>Histórico de Movimentações </h2>
                <%-- MUDANÇA 4: GridView atualizado com novas colunas (Preço, Validade) --%>
                <asp:GridView ID="gvMovimentacoes" runat="server" CssClass="gridview" AutoGenerateColumns="False">
                    <Columns>
                        <asp:BoundField DataField="produto_nome" HeaderText="Produto" />
                        <asp:BoundField DataField="tipo_movimento" HeaderText="Tipo" />
                        <asp:BoundField DataField="preco" HeaderText="Valor (R$)" DataFormatString="{0:C2}" />
                        <asp:BoundField DataField="data_validade" HeaderText="Validade" DataFormatString="{0:dd/MM/yyyy}" NullDisplayText="Indefinida" />
                        <asp:BoundField DataField="data_hora" HeaderText="Data e Hora" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                        <asp:BoundField DataField="funcionario_nome" HeaderText="Registrado por" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </form>
</body>
</html>