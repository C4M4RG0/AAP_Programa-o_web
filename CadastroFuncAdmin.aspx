<%-- MUDANÇA 1: Atualiza o namespace e o nome da classe --%>
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CadastroFuncAdmin.aspx.cs" Inherits="SCEF.sgi.CadastroFuncAdmin" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <%-- MUDANÇA 2: Título da página --%>
    <title>Cadastro de Funcionário/Admin</title>
    <link rel="stylesheet" href="../css/cadastro.css"/>
    <link rel="stylesheet" href="../css/media.css"/>
    <link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Material+Symbols+Outlined:opsz,wght,FILL,GRAD@20..48,100..700,0..1,-50..200" />
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jquery.mask/1.14.16/jquery.mask.min.js"></script>
    
    <style>
        /* Seus estilos CSS originais (sem alteração) */
        .form-container input[type="text"], .form-container input[type="date"],
        .form-container input[type="email"], .form-container input[type="password"],
        .form-container select {
            width: 100%; padding: 10px; margin: 8px 0; border: 1px solid #ccc; border-radius: 4px; font-size: 16px; box-sizing: border-box;
        }
        .radio-group { border: 1px solid #ccc; border-radius: 4px; padding: 10px; margin: 8px 0; display: flex; gap: 20px; }
        
        #container .box-account { text-align: center; }
        .form-container { display: flex; gap: 30px; align-items: flex-start; text-align: left; }
        .form-fields-left { flex: 2; }
        .photo-card-right { flex: 1; border: 2px dashed #ddd; border-radius: 8px; padding: 20px; text-align: center; display: flex; flex-direction: column; align-items: center; }
        .photo-card-right .image-preview { width: 150px; height: 150px; border-radius: 50%; object-fit: cover; border: 3px solid #eee; margin-bottom: 20px; background-color: #f8f8f8; }
        h2.form-title { color: #6F1FBF; margin-bottom: 20px; }

        @media (max-width: 992px) {
            .form-container { flex-direction: column; }
            .photo-card-right { width: 100%; box-sizing: border-box; }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server" enctype="multipart/form-data">
        
        <%-- MUDANÇA 3: Adicionado id="header" e runat="server" para controle no C# (lógica do primeiro admin) --%>
        <header id="header" runat="server">
            <div class="cabecalho">
                <%-- MUDANÇA 4: Título e link de "Voltar" atualizados --%>
                <div class="esquerda"><h1>Cadastro de Funcionário/Admin</h1></div>
                <div class="direita">
                    <a href="InicioAdm.aspx"><span class="material-symbols-outlined">arrow_back</span></a>
                    <asp:LinkButton ID="btnLogout" runat="server" OnClick="Logout_Click" CssClass="logout-button"><span class="material-symbols-outlined">logout</span></asp:LinkButton>
                </div>
            </div>
        </header>

        <div id="container">
            <div class="box-login">
                <div class="box-account">
                    <h2 class="form-title">Informe os dados</h2>
                    
                    <div class="form-container">
                        
                        <%-- COLUNA DA ESQUERDA: Contém todos os campos do formulário --%>
                        <div class="form-fields-left">
                            <asp:ValidationSummary ID="ValidationSummary1" runat="server" ForeColor="Red" HeaderText="Por favor, corrija os seguintes erros:" />

                            <asp:TextBox ID="txtNome" runat="server" placeholder="Nome Completo"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvNome" runat="server" ControlToValidate="txtNome" ErrorMessage="O nome é obrigatório." ForeColor="Red" Display="None" />
                            
                            <asp:TextBox ID="txtCpf" runat="server" placeholder="CPF"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvCpf" runat="server" ControlToValidate="txtCpf" ErrorMessage="O CPF é obrigatório." ForeColor="Red" Display="None" />
                            
                            <asp:TextBox ID="txtData" runat="server" TextMode="Date"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvData" runat="server" ControlToValidate="txtData" ErrorMessage="A data de nascimento é obrigatória." ForeColor="darkRed" Display="None" />
                            
                            <asp:TextBox ID="txtTelefone" runat="server" placeholder="Telefone"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvTelefone" runat="server" ControlToValidate="txtTelefone" ErrorMessage="O telefone é obrigatório." ForeColor="Red" Display="None" />
                            
                            <asp:TextBox ID="txtCep" runat="server" placeholder="CEP" MaxLength="9"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvCep" runat="server" ControlToValidate="txtCep" ErrorMessage="O CEP é obrigatório." ForeColor="Red" Display="None" />
                            
                            <asp:TextBox ID="txtRua" runat="server" placeholder="Rua"></asp:TextBox>
                            <asp:TextBox ID="txtBairro" runat="server" placeholder="Bairro"></asp:TextBox>
                            
                            <asp:TextBox ID="txtNumero" runat="server" placeholder="Número"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvNumero" runat="server" ControlToValidate="txtNumero" ErrorMessage="O número é obrigatório." ForeColor="Red" Display="None" />
                            
                            <asp:TextBox ID="txtComplemento" runat="server" placeholder="Complemento (opcional)"></asp:TextBox>
                            
                            <asp:DropDownList ID="ddlEstadoCivil" runat="server">
                                    <asp:ListItem Value="">Selecione o Estado Civil</asp:ListItem>
                                    <asp:ListItem>Solteiro(a)</asp:ListItem>
                                    <asp:ListItem>Casado(a)</asp:ListItem>
                                    <asp:ListItem>Divorciado(a)</asp:ListItem>
                                    <asp:ListItem>Viúvo(a)</asp:ListItem>
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvEstadoCivil" runat="server" ControlToValidate="ddlEstadoCivil" InitialValue="" ErrorMessage="O estado civil é obrigatório." ForeColor="Red" Display="None" />

                            <asp:TextBox ID="txtEmail" runat="server" placeholder="E-mail" TextMode="Email"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="O e-mail é obrigatório." ForeColor="Red" Display="None" />
                            
                            <p>Função no sistema:</p>
                            <div class="radio-group" id="funcaoRadioButtons">
                                <%-- MUDANÇA 5: Radio buttons atualizados para o SCEF --%>
                                <label><asp:RadioButton ID="rbnFuncionario" runat="server" GroupName="funcao" Text="Funcionário" AutoPostBack="true" OnCheckedChanged="FuncaoSistema_CheckedChanged" /></label>
                                <label><asp:RadioButton ID="rbnAdministrador" runat="server" GroupName="funcao" Text="Administrador" AutoPostBack="true" OnCheckedChanged="FuncaoSistema_CheckedChanged" /></label>
                            </div>
                            <asp:CustomValidator ID="cvFuncao" runat="server" ErrorMessage="A seleção da função é obrigatória." ClientValidationFunction="validateFuncao" ForeColor="Red" Display="None"></asp:CustomValidator>

                            <%-- MUDANÇA 6: Removido o DropDown de "Cargo Ministerial" --%>

                            <div id="passwordFields" runat="server">
                                <asp:TextBox ID="txtSenha" runat="server" TextMode="Password" placeholder="Senha"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvSenha" runat="server" ControlToValidate="txtSenha" ErrorMessage="A senha é obrigatória." ForeColor="Red" Display="None" />
                                
                                <asp:TextBox ID="txtCsenha" runat="server" TextMode="Password" placeholder="Confirmar Senha"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvCsenha" runat="server" ControlToValidate="txtCsenha" ErrorMessage="A confirmação da senha é obrigatória." ForeColor="Red" Display="None" />
                            </div>
                            
                            <asp:Button ID="btnCriarConta" runat="server" Text="Criar conta" OnClick="btnCriarConta_Click" />
                            <asp:Label ID="lblMensagem" runat="server" Text=""></asp:Label>
                        </div>

                        <%-- COLUNA DA DIREITA: Contém apenas o card de upload de foto --%>
                        <div class="photo-card-right">
                            <h3>Foto do Perfil</h3>
                            <%-- MUDANÇA 7: Caminho da imagem default atualizado (verifique seu caminho) --%>
                            <asp:Image ID="imgPreview" runat="server" CssClass="image-preview" ImageUrl="../src/images/perfil_default.png" />
                            <asp:FileUpload ID="fuFotoPerfil" runat="server" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>
    
    <script type="text/javascript">
        $(document).ready(function () {
            // Máscaras (sem alteração)
            $('#<%= txtCpf.ClientID %>').mask('000.000.000-00');
            $('#<%= txtTelefone.ClientID %>').mask('(00) 00000-0000');
            $('#<%= txtCep.ClientID %>').mask('00000-000');

            // Preview da Imagem (sem alteração)
            $("#<%= fuFotoPerfil.ClientID %>").change(function () {
                if (this.files && this.files[0]) {
                    var reader = new FileReader();
                    reader.onload = function (e) { $('#<%= imgPreview.ClientID %>').attr('src', e.target.result); }
                    reader.readAsDataURL(this.files[0]);
                }
            });

            // Lógica do CEP (sem alteração)
            $("#<%= txtCep.ClientID %>").blur(function () {
                var cep = $(this).val().replace(/\D/g, '');
                if (cep.length == 8) {
                    $("#<%= txtRua.ClientID %>").val("Buscando...");
                    $("#<%= txtBairro.ClientID %>").val("Buscando...");
                    $.getJSON("https://viacep.com.br/ws/" + cep + "/json/?callback=?", function (dados) {
                        if (!("erro" in dados)) {
                            $("#<%= txtRua.ClientID %>").val(dados.logradouro);
                            $("#<%= txtBairro.ClientID %>").val(dados.bairro);
                            $("#<%= txtNumero.ClientID %>").focus();
                        } else {
                            alert("CEP não encontrado.");
                            $("#<%= txtRua.ClientID %>").val("");
                            $("#<%= txtBairro.ClientID %>").val("");
                        }
                    });
                }
            });
        });

        <%-- MUDANÇA 8: Validação de JS atualizada para os novos IDs --%>
        function validateFuncao(source, args) {
            args.IsValid = $("#<%= rbnFuncionario.ClientID %>").is(":checked") || $("#<%= rbnAdministrador.ClientID %>").is(":checked");
        }
    </script>
</body>
</html>