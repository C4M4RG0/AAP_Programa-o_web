<%-- MUDANÇA 1: Namespace e classe atualizados --%>
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="InicioFunc.aspx.cs" Inherits="SCEF.sgi.InicioFunc" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.1/css/all.min.css" />
<link rel="stylesheet" href="../src/styles/styles.css"/>
<link rel="stylesheet" href="../src/styles/styles1.css"/>
    <link rel="stylesheet" href="../css/media.css"/>
<link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0-beta3/css/all.min.css"/>
<script src="https://cdnjs.cloudflare.com/ajax/libs/jquery/3.7.1/jquery.min.js"></script>
<script src="https://unpkg.com/scrollreveal"></script>
    <%-- MUDANÇA 2: Título da página --%>
    <title>SCEF - Painel do Funcionário</title>
    
    <%-- MUDANÇA 3: Estilo para corrigir o tamanho da imagem do banner --%>
    <style>
        #banner {
            max-width: 450px; 
            margin-left: 30px; 
        }

        #banner img {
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
            <%-- MUDANÇA 4: Logo e ícone atualizados --%>
            <i class="fa-solid fa-box-archive" id="nav_logo"> SCEF</i>
            
            <ul id="nav_list">
                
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
        <h1 class="title">
            <%-- MUDANÇA 5: Título personalizado (usando Literal para consistência) --%>
            Bem-vindo, <span><asp:Literal ID="litUserName" runat="server" Text="Funcionário" /></span>!
        </h1>

        <%-- MUDANÇA 6: Descrição e links sociais removidos/atualizados --%>
        <p class="description">
            Utilize o menu abaixo para registrar as movimentações
            de entrada e saída de produtos no estoque ou para
            alterar sua senha de acesso.
        </p>

        <%-- Links sociais removidos --%>
    </div>

    <div id="banner">
        <%-- MUDANÇA 7: Imagem do banner atualizada --%>
        <img src="../src/images/scef_semfundo.png" alt="Logo da Farmácia"/>
    </div>
</section>
        
        <%-- MUDANÇA 8: Versículo do dia removido --%>

        <%-- MUDANÇA 9: Menu de cards 100% atualizado para as funções do Funcionário --%>
        <section id="menu">
            <div class="container">
                
                <div class="card">
                    <h2>Operação</h2>
                    <i <i class="fa-solid fa-vial-circle-check fa-3x"></i></i> 
                    <p>Registrar entrada e saída de produtos.</p>
                    <a href="Operacao.aspx">Acessar</a>
                </div>

                <div class="card">
                    <h2>Alterar Minha Senha</h2>
                    <i class="fas fa-lock fa-3x"></i>
                    <p>Atualize sua senha de acesso.</p>
                    <a href="AlterarSenha.aspx">Acessar</a>
                </div>
                
           </div>    
        </section>

    </main>

    
    <footer>
        
        <div id="footer_items">
            <%-- MUDANÇA 10: Copyright e links sociais atualizados --%>
            <span id="copyright">
                &copy 2025 SCEF. Todos os direitos reservados.
            </span>

            <%-- Links sociais removidos --%>
        </div>
    </footer>
    </form>
    <script src="../src/javascript/script.js"></script>
</body>
</html>