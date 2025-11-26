using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication7
{
    public partial class WELCOME : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Name"] != null)
            {
                Label1.Text = "Welcome, " + Session["Name"] + "!<br/><br/>" +
                                  "Your Details:<br/>" +
                                  "Contact: " + Session["Contact"] + "<br/>" +
                                  "Email: " + Session["Email"] + "<br/>" +
                                  "Birthdate: " + Session["Birth"];
            }
            else
            {
                Response.Redirect("WebForm1.aspx");
            }
        }
    }
}