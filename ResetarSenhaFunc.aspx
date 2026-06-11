
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ResetarSenhaFunc.aspx.cs" Inherits="SCEF.sgi.ResetarSenhaFunc" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Resetar Senha de Funcionário</title>
    <link rel="stylesheet" href="../css/cadastro.css"/>
    <link rel="stylesheet" href="../css/media.css"/>
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Material+Symbols+Outlined:opsz,wght,FILL,GRAD@20..48,100..700,0..1,-50..200" />
<style>
   /* Estilos dos botões (Mantidos) */
#btnBuscar { background-color: #F27B50; color: #fff; padding: 10px 20px; border: none; border-radius: 5px; cursor: pointer; margin-left: 10px; }
#btnBuscar:hover { background-color: #E66A40; } /* Ajuste hover */
#btnResetarSenha { background-color: #dc3545; color: #fff; padding: 10px 20px; border: none; border-radius: 5px; cursor: pointer; }
#btnResetarSenha:hover { background-color: #c82333; }

/* Estilos para a Seção de Busca */
.search-section {
    display: flex;
    align-items: center;
    margin-bottom: 20px;
}
.search-label {
    color: blue;
    font-weight: bold;
    margin-right: 10px;
}
.search-input {
    padding: 8px;
    font-size: 16px;
    border: 1px solid #ccc;
    border-radius: 4px;
    flex-grow: 1; /* Faz o input ocupar o espaço disponível */
    max-width: 300px; /* Limita a largura máxima do input */
}

/* Container Flex para Info e Foto */
.info-photo-container {
    display: flex;
    gap: 20px; /* Espaço entre os cards */
    align-items: flex-start; /* Alinha os cards pelo topo */
    margin-bottom: 20px;
    flex-wrap: nowrap;
    width: 100%;
    box-sizing: border-box;
}

/* Estilo Base do Card (similar ao InicioAdm) */
.card {
    background-color: #f8f9fa;
    border: 1px solid #dee2e6;
    border-radius: 8px;
    padding: 20px;
    text-align: left; /* Alinha texto à esquerda por padrão */
}

/* Card de Informações */
.info-card {
    flex: 2; /* Ocupa 2/3 do espaço */
    min-width:0;
}
.info-card h3 {
    margin-top: 0;
    color: var(--color-primary-4, #1f2abf); /* Cor primária do sistema */
    margin-bottom: 15px;
}
.user-info-label {
    display: block; /* Garante quebra de linha */
    color: darkblue;
    font-weight: bold;
    margin-bottom: 8px;
}

/* Card de Foto */
.photo-card {
    flex: 2; /* Ocupa 1/3 do espaço */
    min-width: 0;
    text-align: center; /* Centraliza o ícone e texto */
    display: flex;
    flex-direction: column;
    align-items: center;
    justify-content: center;
    min-height: 150px; /* Altura mínima para visualização */
}
/* Estilo para a Imagem do Funcionário (REGRA FALTANTE) */
.funcionario-photo {
    display: block;
    width: 150px;  /* Largura fixa */
    height: 150px; /* Altura fixa */
    max-width: 100%; /* Garante que não ultrapasse o card em telas pequenas */
    border-radius: 30%; /* Foto redonda */
    object-fit: cover; /* Cobre a área 150x150 sem distorcer */
    border: 3px solid #eee;
    margin-bottom: 10px;
}

/* Card de Instrução */
.instruction-card {
    position: absolute; /* Posicionamento absoluto */
    top: 20px;          /* Distância do topo */
    right: 20px;         /* Distância da direita */
    width: 250px;       /* Largura fixa (ajuste se necessário) */
    background-color: #e7f3fe; /* Fundo azul claro (ou outra cor suave) */
    border-color: #b8daff;     /* Borda azul claro */
}
.instruction-text {
    color: darkblue; /* Cor do texto conforme solicitado */
    font-size: 0.9em;
    margin: 0; /* Remove margens padrão do parágrafo */
}

/* Ajuste Responsivo (opcional, para telas menores) */
@media (max-width: 768px) {
    .info-photo-container {
        flex-direction: column; /* Coloca os cards um sobre o outro */
    }
    .instruction-card {
        position: static; /* Volta ao fluxo normal */
        width: auto;      /* Largura automática */
        margin-bottom: 20px;
        order: -1;        /* Coloca o card de instrução antes da busca */
    }
    .search-section {
        flex-direction: column;
        align-items: stretch;
    }
    .search-input {
        max-width: none;
        margin-bottom: 10px;
    }
    #btnBuscar {
        margin-left: 0;
    }
}
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <header>
            <div class="cabecalho">
                <div class="esquerda">
                    <h1>Resetar Senha</h1>
                </div>
                <div class="direita">
                    <%-- MUDANÇA 2: Link de "Voltar" aponta para o Início do Admin --%>
                    <a href="InicioAdm.aspx">
                        <span class="material-symbols-outlined">
                            arrow_back
                        </span>
                    </a>
                    <a>
                        <asp:LinkButton ID="btnLogout" runat="server" OnClick="Logout_Click" CssClass="logout-button">
                            <span class="material-symbols-outlined">logout</span>
                        </asp:LinkButton>
                    </a>
                </div>
            </div>
        </header>
        <div id="container">
            <div class="box-login">
                <div class="box-account">
                    <br />
                    <h2 style="color: Darkblue">Informe o CPF do funcionário</h2>
                    <br />
                    <asp:TextBox ID="txtCpf" runat="server" placeholder="Digite o CPF" />
                    <asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClick="btnBuscar_Click" />
                    <br /><br />

                    <%-- Container Flex para os Cards de Informação e Foto --%>
                    <div class="info-photo-container"> <%-- <<< ESTE DIV É ESSENCIAL --%>

                        <%-- Card de Informações do Usuário (Adicione a classe 'info-card') --%>
                        <div class="card info-card">  <%-- <<< ADICIONE info-card AQUI --%>
                            <h3>Dados do Funcionário</h3> <%-- Adiciona um título ao card --%>
                            <asp:Label ID="lblNomeUsuario" runat="server" CssClass="user-info-label" style="color:black" Font-Bold="True" /><br />
                            <asp:Label ID="lblTelefoneUsuario" runat="server" CssClass="user-info-label" style="color:black" Font-Bold="True" /><br />
                            <asp:Label ID="lblFuncaoUsuario" runat="server" CssClass="user-info-label" style="color:black" Font-Bold="True" /><br />
                        </div>

                        <%-- Card da Foto (Já tem a classe photo-card) --%>
                        
                        <div class="card photo-card">
                            <h3>Foto</h3>
                            <asp:Image ID="imgFotoFuncionario" runat="server"
                                CssClass="funcionario-photo"
                                ImageUrl="../src/images/perfil_default.png"
                                AlternateText="Foto" />
                        </div>

                    </div> <%-- <<< FIM do info-photo-container --%>
                    <br />

                    <%-- Botão de Resetar e Mensagem --%>
                    <p>Ao clicar, a senha do usuário será definida como o CPF e ele será forçado a criar uma nova senha no próximo login.</p>
                    <br />
                    
                    
                    <%-- MUDANÇA 3: ID e Texto do botão atualizados --%>
                    <asp:Button ID="btnResetarSenha" runat="server" Text="Resetar Senha" OnClick="btnResetarSenha_Click" Enabled="false" />
                <br />
                    <asp:Label ID="lblMensagem" runat="server" Text="" style="color:red"></asp:Label>
                </div>
            </div>
        </div>
    </form>
</body>
</html>