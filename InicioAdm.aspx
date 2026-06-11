<%-- MUDANÇA 1: Namespace e classe atualizados --%>
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="InicioAdm.aspx.cs" Inherits="SCEF.sgi.InicioAdm" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.1/css/all.min.css" />
    <link rel="stylesheet" href="../src/styles/styles.css"/>
<link rel="stylesheet" href="../src/styles/styles1.css"/>
    <link rel="stylesheet" href="../css/media.css"/>
<script src="https://cdnjs.cloudflare.com/ajax/libs/jquery/3.7.1/jquery.min.js"></script>
<script src="https://unpkg.com/scrollreveal"></script>
    <title>SCEF - Painel do Administrador</title> 
    <style>
        #banner {
            /* Define o tamanho máximo do contêiner da imagem */
            max-width: 550px; /* Você pode ajustar esse tamanho se precisar */

            /* ==============================================
            CONTROLE DA POSIÇÃO (ESQUERDA / DIREITA)
            ==============================================
            */

            /* PARA MOVER A IMAGEM MAIS PARA A DIREITA:
               Aumente o valor do 'margin-left'. 
               Isso cria mais "espaço à esquerda", empurrando o bloco para a direita.
               Exemplos:
               margin-left: 50px;
               margin-left: 100px;
               margin-left: 10%;  (10% do espaço)
            */
            margin-left: 100px;  /* <-- AUMENTE ESTE VALOR PARA IR PARA A DIREITA */


            /* PARA MOVER A IMAGEM MAIS PARA A ESQUERDA:
               Diminua o valor do 'margin-left'.
               Exemplos:
               margin-left: 10px;
               margin-left: 0;    /* <-- USE 0 PARA ENCOSTAR O MÁXIMO À ESQUERDA */
            */
        }

        #banner img {
            /* Isso faz a imagem preencher o contêiner #banner */
            width: 100%;
            height: auto;
            display: block;
        }
    </style>
    
</head>
<body>
    <form id="form1" runat="server">
           <header>
            
    <nav id="navbar">
        <%-- MUDANÇA 2: Logo atualizado para um ícone de farmácia/estoque --%>
        <i class="fa-solid fa-pills" id="nav_logo"> SCEF</i>
        
        <ul id="nav_list">
            <%-- Você pode adicionar links de navegação aqui se quiser --%>
        </ul>

        <asp:Button ID="btnLogout" runat="server" Text="Sair" CssClass="btn-default" OnClick="btnLogout_Click" />

        <button id="mobile_btn">
            <i class="fa-solid fa-bars"></i>
        </button>
    </nav>

    
</header>

<main id="content">
    <section id="home">
        <div class="shape"></div>
        <div id="cta">
            <%-- MUDANÇA 3: Título personalizado com o nome do Admin --%>
            <h1 class="title">
                Bem-vindo, <asp:Literal ID="litUserName" runat="server" Text="Admin" />!
                <span>SCEF</span>
            </h1>
                
            
            <p class="description">
                Gerencie o estoque, relatórios e funcionários
                do seu estabelecimento.
            </p>

            <%-- MUDANÇA 4: Removidos botões de rede social --%>
        </div>

        <div id="banner">
            <%-- MUDANÇA 5: Imagem do banner atualizada --%>
            <img src="../src/images/scef_semfundo.png" alt="Logo da Farmácia"/>
        </div>
    </section>

    <%-- MUDANÇA 6: Cards de menu 100% atualizados para as funções do Admin SCEF --%>
    <section id="menu">
        <div class="container">
            
            <div class="card">
                <h2>Operação</h2>
                <i class="fa-solid fa-vial-circle-check fa-3x"></i>
                <p>Registrar entrada e saída de produtos.</p>
                <a href="Operacao.aspx">Acessar</a>
            </div>
            
            <div class="card">
                <h2>Relatório de Operações</h2>
                <i class="fas fa-chart-bar fa-3x"></i>
                <p>Visualize o histórico de movimentações.</p>
                <a href="RelatorioOperacao.aspx">Acessar</a>
            </div>

            <div class="card">
                <h2>Relatório de Funcionários</h2>
                <i class="fas fa-users fa-3x"></i>
                <p>Veja todos os funcionários registrados.</p>
                <a href="RelatorioFunc.aspx">Acessar</a>
            </div>

            <div class="card">
                <h2>Cadastrar Funcionário</h2>
                <i class="fas fa-user-plus fa-3x"></i>
                <p>Adicione (pré-cadastro) um funcionário.</p>
                <a href="CadastroFuncAdmin.aspx">Acessar</a>
            </div>

            <div class="card">
                <h2>Alterar Minha Senha</h2>
                <i class="fas fa-lock fa-3x"></i>
                <p>Atualize sua própria senha de acesso.</p>
                <a href="AlterarSenha.aspx">Acessar</a>
            </div>
            <div class="card">
                <h2>Resetar Senha Funcionário</h2>
                <i class="fas fa-key fa-3x"></i> 
                <p>Redefina a senha de um funcionário (para o CPF).</p>
                <a href="ResetarSenhaFunc.aspx">Acessar</a> 
            </div>

        </div>
        
    </section>

</main>


<footer>
    
    <div id="footer_items">
        <span id="copyright">
            <%-- MUDANÇA 7: Copyright atualizado --%>
            &copy 2025 SCEF. Todos os direitos reservados.
        </span>
        <%-- MUDANÇA 8: Removidos botões de rede social do footer --%>
    </div>
</footer>
    </form>
    <script src="../src/javascript/script.js"></script>
</body>
</html>