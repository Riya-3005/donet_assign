using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication2
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {

                int sub1 = int.Parse(TextBox3.Text);
                int sub2 = int.Parse(TextBox4.Text);
                int sub3 = int.Parse(TextBox5.Text);
                int sub4 = int.Parse(TextBox6.Text);
                int sub5 = int.Parse(TextBox7.Text);

                int total = sub1 + sub2 + sub3 + sub4 + sub5;
                double percentage = total / 5.0;

                string result = "pass";

                Label8.Text = $"total: {total} ,parcentage: {percentage}%,result:{result}";
            }
            else
            {
                Label8.Text = "fail";
            }
        }
                protected void CustomValidator1_ServerValidate(object source, ServerValidateEventArgs args)
                {
                    int sub1 = int.Parse(TextBox3.Text);
                    int sub2 = int.Parse(TextBox4.Text);
                    int sub3 = int.Parse(TextBox5.Text);
                    int sub4 = int.Parse(TextBox6.Text);
                    int sub5 = int.Parse(TextBox7.Text);


                    args.IsValid = sub1 >= 35 && sub2 >= 35 && sub3 >= 35 && sub4 >= 35 && sub5 >= 35;


                }
    }
}