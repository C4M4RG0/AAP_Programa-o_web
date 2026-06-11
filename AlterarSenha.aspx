<%-- MUDANÇA 1: Namespace e classe atualizados --%>
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AlterarSenha.aspx.cs" Inherits="SCEF.sgi.AlterarSenha" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
<meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Alterar Minha Senha - SCEF</title>
    <link rel="stylesheet" href="../css/style.css"/> <%-- Reutiliza o CSS do Login --%>
<link rel="stylesheet" href="../css/media.css"/>
<link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Material+Symbols+Outlined:opsz,wght,FILL,GRAD@20..48,100..700,0..1,-50..200" />
   
</head>
   
<body class="login-page">
    <form id="form1" runat="server">
            <div id="container">
            <div class="banner">
                <img src="../src/images/scef_preto.jpg" alt="Logo da Farmácia"/>
            </div>

            <div class="box-login">
                
                <div class="box-account" style="text-align:left;">
                    <h2>Alterar Senha</h2>
                    <br />
                    
                    <p>Usuário: <asp:Label ID="lblNomeUsuario" runat="server" Font-Bold="true" Text="Nome"></asp:Label></p>
                    
                    <div class="input-group" style="margin-bottom: 10px;">
                        <label>Senha Antiga:</label>
                        <asp:TextBox ID="txtSenhaAntiga" runat="server" TextMode="Password" placeholder="Digite sua senha atual"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvSenhaAntiga" runat="server" ControlToValidate="txtSenhaAntiga" ErrorMessage="Senha antiga é obrigatória." ForeColor="Red" Display="Dynamic" />
                    </div>

                    <div class="input-group" style="margin-bottom: 10px;">
                        <label>Nova Senha:</label>
                        <asp:TextBox ID="txtNovaSenha" runat="server" TextMode="Password" placeholder="Mínimo 8 caracteres"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvNovaSenha" runat="server" ControlToValidate="txtNovaSenha" ErrorMessage="Nova senha é obrigatória." ForeColor="Red" Display="Dynamic" />
                    </div>
                    
                    <div class="input-group" style="margin-bottom: 15px;">
                        <label>Confirmar Nova Senha:</label>
                        <asp:TextBox ID="txtConfirmarNovaSenha" runat="server" TextMode="Password" placeholder="Repita a nova senha"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvConfirmarNovaSenha" runat="server" ControlToValidate="txtConfirmarNovaSenha" ErrorMessage="Confirmação é obrigatória." ForeColor="darkRed" Display="Dynamic" />
                    </div>

                    <br />
                    
                        
                    <asp:Button ID="btnConfirmarAlteracao"  runat="server" Text="Confirmar Alteração" OnClick="btnConfirmarAlteracao_Click" cssClass="btn-padrao"/> 
                    
                    <br /><br />
                    <asp:Label ID="lblMensagem" runat="server" Text="" Font-Bold="true"></asp:Label>  
                    <br /><br />
                    
                    <%-- Link de "Voltar" dinâmico --%>
                    <a id="linkVoltar" runat="server" href="InicioAdm.aspx" style="text-decoration:none; color: darkblue">
                        <span class="material-symbols-outlined" style="vertical-align: middle;">arrow_back </span>  <h2>Voltar</h2>
                    </a>
                </div>
            </div>
        </div>
    </form>
</body>
</html>