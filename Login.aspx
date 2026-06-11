<%-- MUDANÇA 1: Namespace atualizado para o novo projeto SCEF --%>
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="SCEF.sgi.login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>SCEF - Login</title>
    <link rel="stylesheet" href="../css/style.css"/>
    <link rel="stylesheet" href="../css/media.css"/>
</head>
<body class="login-page">
        <form id="form1" runat="server">
    <div id="container">
    <div class="banner">
        <%-- MUDANÇA 2: Imagem atualizada. Troque 'logo_farmacia.png' pelo nome da sua imagem --%>
        <img src="../src/images/scef_preto.jpg" alt="Logo da Farmácia"/>
    
    </div>
        
    <div class="box-login">
        <h1>
                    Seja bem-vindo ao SCEF</h1>

    <div class="box">
    <h2>Entre na sua conta</h2>

    <asp:TextBox ID="txtCpf" runat="server" placeholder="CPF" MaxLength="14"></asp:TextBox>
    <asp:TextBox ID="txtSenha" runat="server" TextMode="Password" placeholder="Senha"></asp:TextBox>

    <asp:Button ID="btnLogin" runat="server" Text="Entrar" OnClick="btnLogin_Click" />
    
    <br />
    <asp:Label ID="lblMensagem" runat="server" Text="" style="color:red;"></asp:Label> <%-- Mudei a cor para vermelho para erros --%>
    
    <div style="text-align: center; margin-top: 15px;">
        <%-- MUDANÇA 3: Link aponta para a página de cadastro correta e começa invisível --%>
        <asp:HyperLink ID="hlCadastrar" runat="server" NavigateUrl="CadastroFuncAdmin.aspx" 
            Visible="false">Não há contas? Cadastre o primeiro Administrador</asp:HyperLink>
    </div>
</div>
    </div>
</div>
</form>
</body>
</html>