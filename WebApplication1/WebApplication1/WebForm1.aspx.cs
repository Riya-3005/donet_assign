using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication1
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if ((!RadioButton1.Checked && !RadioButton2.Checked) ||
                    (!RadioButton3.Checked && !RadioButton4.Checked))
            {
                Label3.Text = "select a gender & hobby";
                Label1.Text = "";
            }
            else
            {
                string selected = "select gender: " + (RadioButton1.Checked ? "male" : "female") + ",hobby: " + (RadioButton3.Checked ? "rading" : "travel");
                Label3.Text = "";
                Label1.Text= selected;
            }

            }
        }
}
