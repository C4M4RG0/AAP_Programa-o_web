<%-- MUDANÇA 1: Namespace e classe atualizados --%>
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CriarSenha.aspx.cs" Inherits="SCEF.sgi.CriarSenha" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
<meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <%-- MUDANÇA 2: Título da página --%>
    <title>Criação de Senha - SCEF</title>
    <link rel="stylesheet" href="../css/style.css"/>
<link rel="stylesheet" href="../css/media.css"/>
</head>
<body class="login-page">
    <form id="form1" runat="server">
            <div id="container">
            <div class="banner">
                <%-- MUDANÇA 3: Imagem do logo atualizada --%>
                <img src="../src/images/scef_preto.png" alt="Logo da Farmácia"/>
            </div>

            <div class="box-login">
                
                <div class="box-account">
                    <%-- MUDANÇA 4: Textos atualizados --%>
                    <h2>Crie sua senha de acesso</h2>
                    <br />
                    <p class="texto">Bem-vindo, funcionário:</p>
                    <asp:Label ID="lblNome" runat="server" Text="" style="color:midnightblue; font-weight:bold;"></asp:Label>
                    <p class="texto" >CPF:</p>
                    <asp:Label ID="lblCPF" runat="server" Text="" style="color:midnightblue; font-weight:bold;"></asp:Label>

                 <asp:TextBox ID="txtSenha" runat="server" TextMode="Password" placeholder="Nova Senha"></asp:TextBox>
                 <asp:TextBox ID="txtConfirmarSenha" runat="server" TextMode="Password" placeholder="Confirmar Nova Senha"></asp:TextBox>
                    
                    <br />
                    <asp:Button ID="btnAlterarSenha" runat="server" Text="Confirmar Senha" OnClick="btnAlterarSenha_Click" />
                    
                    <br />
                    <%-- MUDANÇA 5: Cor da mensagem de erro --%>
                    <asp:Label ID="lblMensagem" runat="server" Text="" style="color:darkred"></asp:Label>  
                </div>
            </div>
        </div>
    </form>

</body>
</html>