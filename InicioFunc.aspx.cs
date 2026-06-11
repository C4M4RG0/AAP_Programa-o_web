using System;
using System.Web.UI;
using System.Web.UI.WebControls; // Adicionado para o Literal

// MUDANÇA 1: Namespace e Classe atualizados
namespace SCEF.sgi
{
    public partial class InicioFunc : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Protegendo o acesso à página
            if (Session["UserId"] == null)
            {
                Response.Redirect("Login.aspx");
                return; // Impede o resto da página de carregar
            }

            // MUDANÇA 2: Garante que apenas usuários "Funcionario" acessem
            string userFuncao = Session["UserFuncao"]?.ToString() ?? "";

            if (userFuncao.Equals("Administrador", StringComparison.OrdinalIgnoreCase))
            {
                // Se um 'Admin' tentar acessar, é levado para a página correta
                Response.Redirect("InicioAdm.aspx");
                return;
            }
            else if (!userFuncao.Equals("Funcionario", StringComparison.OrdinalIgnoreCase))
            {
                // Se for qualquer outra coisa (ou vazio), vai para o Login
                Response.Redirect("Login.aspx");
                return;
            }


            if (!IsPostBack)
            {
                CarregarNomeUsuario();
                // MUDANÇA 3: Chamada para o versículo aleatório removida
            }
        }

        private void CarregarNomeUsuario()
        {
            if (Session["UserName"] != null)
            {
                string nomeCompleto = Session["UserName"].ToString();
                string[] partesNome = nomeCompleto.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                // MUDANÇA 4: Busca o controle "litUserName"
                if (FindControl("litUserName") is Literal lit)
                {
                    if (partesNome.Length > 0)
                    {
                        lit.Text = partesNome[0]; // Exibe o primeiro nome
                    }
                }
            }
        }

        // MUDANÇA 5: Métodos desnecessários removidos (ExibirVersiculoAleatorio, Button_Click, RedirecionarPorFuncao)

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }
    }
}