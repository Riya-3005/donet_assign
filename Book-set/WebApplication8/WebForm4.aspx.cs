using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using MySql.Data.MySqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication8
{
    public partial class WebForm4 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click1(object sender, EventArgs e)
        {
            string username = TextBox1.Text;
            string pass = TextBox2.Text;

            string connStr = ConfigurationManager.ConnectionStrings["MySqlConn"].ConnectionString;
            using (MySqlConnection con = new MySqlConnection(connStr))
            {
                con.Open();
                String query = "select count(*)  from admine where username=@u and pass=@p";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", pass);

                int count = Convert.ToInt32(cmd.ExecuteScalar() ?? 0);
                if (count == 1)
                {
                    Session["username"] = username;
                    Response.Redirect("webForm5.aspx");
                }
                else
                {
                    Response.Write("invalid password and username");
                }
            }
        }
    }
}