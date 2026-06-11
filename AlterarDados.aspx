<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AlterarDados.aspx.cs" Inherits="SGI.sgi.AlterarDados" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
      <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Alterar Dados</title>
    <link rel="stylesheet" href="../css/cadastro.css"/>
     <link rel="stylesheet" href="../css/media.css"/>
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Material+Symbols+Outlined:opsz,wght,FILL,GRAD@20..48,100..700,0..1,-50..200" />
</head>
<%-- MUDANÇA 1: Adicionado o enctype para permitir o upload de arquivos --%>
<body>
    <form id="form1" runat="server" enctype="multipart/form-data">
        <header>
            <div class="cabecalho">
                <div class="esquerda"><h1>Alterar Dados do Membro</h1></div>
                <div class="direita">
                    <asp:LinkButton ID="btnButton" runat="server" OnClick="Button_Click" CssClass="logout-button"><span class="material-symbols-outlined">arrow_back</span></asp:LinkButton>
                    <asp:LinkButton ID="btnLogout" runat="server" OnClick="Logout_Click" CssClass="logout-button"><span class="material-symbols-outlined">logout</span></asp:LinkButton>
                </div>
            </div>
        </header>
        <div id="container">
            <div class="box-login">
                <div class="box-account">
                    <br />
                    <h2>Informe os novos dados</h2>
                    <br />
                    <asp:Label ID="lblNome" runat="server" style="color:blueviolet" Font-Bold="True" />
                    <br /><br />
                    <asp:Label ID="lblCpf" runat="server" style="color:blueviolet" Font-Bold="True" />
                    <br />

                    <%-- MUDANÇA 2: Painel de Upload de Foto (só para o Secretário) --%>
                    <asp:Panel ID="pnlUploadFoto" runat="server" Visible="false">
                        <hr />
                        <h3>Alterar Foto do Perfil</h3>
                        <p>Foto Atual:</p>
                        <asp:Image ID="imgPerfil" runat="server" Width="100px" Height="133px" style="border: 1px solid #ddd;" />
                        <br /><br />
                        <p>Enviar nova foto (opcional):</p>
                        <asp:FileUpload ID="fuFotoPerfil" runat="server" />
                        <hr />
                    </asp:Panel>
                    
                    <asp:TextBox ID="txtTelefone" runat="server" placeholder="Telefone" MaxLength="15"></asp:TextBox>
                    <asp:TextBox ID="txtEndereco" runat="server" placeholder="Endereço"></asp:TextBox>
                    <asp:DropDownList ID="ddlEstadoCivil" runat="server">
                          <asp:ListItem>Solteiro(a)</asp:ListItem>
  <asp:ListItem>Casado(a)</asp:ListItem>
  <asp:ListItem>Divorciado(a)</asp:ListItem>
  <asp:ListItem>Viúvo(a)</asp:ListItem>
                    </asp:DropDownList>
                    <asp:TextBox ID="txtEmail" runat="server" placeholder="E-mail" TextMode="Email"></asp:TextBox>
                    <br />
                    <asp:Button CssClass="btnAlterarDados" ID="btnAlterarDados" runat="server" Text="Salvar Alterações" OnClick="btnAlterarDados_Click" />
                    <br /><br />
                    <asp:Label ID="lblMensagem" runat="server" Text="" style="color:blueviolet"></asp:Label>
                </div>
            </div>
        </div>
    </form>
</body>
</html>