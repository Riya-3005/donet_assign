using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication7
{
    public partial class login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (Session["email"] != null && Session["Contact"] != null)
            {
                if (TextBox1.Text == Session["Email"].ToString() && TextBox2.Text == Session["Contact"].ToString())
                {
                    Response.Redirect("WELCOME.aspx");
                }
                else
                {
                    Label1.Text = "Invalid Email or Contact No.";
                }
            }
            else
            {
                Label1.Text = "Please register first.";
            }
        }
    }
}