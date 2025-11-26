using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication6
{
    public partial class WebForm2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["RollNo"] != null)
            {
                Label1.Text = Session["RollNo"].ToString();
                Label2.Text = Session["Name"].ToString();
                Label3.Text = Session["Course"].ToString();
            }
            else
            {
                Response.Redirect("Page1.aspx");
            }
        }
    }
}