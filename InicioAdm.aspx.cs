using System;
using System.Web.UI;
using System.Web.UI.WebControls; // Adicionado para o Literal

// MUDANÇA 1: Namespace e Classe atualizados
namespace SCEF.sgi
{
    public partial class InicioAdm : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // MUDANÇA 2: Verificação de segurança
            if (Session["UserId"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            // MUDANÇA 3: Garante que apenas o "Administrador" acesse esta página
            string userFuncao = Session["UserFuncao"]?.ToString() ?? "";

            // Compara ignorando maiúsculas/minúsculas
            if (!userFuncao.Equals("Administrador", StringComparison.OrdinalIgnoreCase))
            {
                // Se um 'Funcionario' tentar acessar, será levado a página dele
                Response.Redirect("InicioFunc.aspx");
                return;
            }

            // MUDANÇA 4: Personaliza o "Bem-vindo"
            if (!IsPostBack)
            {
                if (FindControl("litUserName") is Literal lit)
                {
                    lit.Text = Session["UserName"]?.ToString() ?? "Admin";
                }
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }
    }
}