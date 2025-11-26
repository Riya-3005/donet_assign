using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace WebApplication7
{
    public partial class ragister : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Session["Name"] = TextBox1.Text;
            Session["Contact"] = TextBox2.Text;
            Session["Email"] =  TextBox3.Text;
            Session["Birth"] = TextBox4.Text;

           
            Response.Redirect("login.aspx");
        }
    
    }
}