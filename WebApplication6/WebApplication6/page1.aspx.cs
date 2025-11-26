using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace WebApplication6
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Session["RollNo"] = TextBox1.Text;
            Session["Name"] = TextBox2.Text;
            Session["Course"] = TextBox3.Text;

            Response.Redirect("Page2.aspx");
        }
    }
}