using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using MySql.Data.MySqlClient;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication8
{
    public partial class WebForm5 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void ADD1_Click(object sender, EventArgs e)
        {
            string BookTitle = b1.Text;
            string Author = a1.Text;
            string Status = s1.Text;


            string constr = System.Configuration.ConfigurationManager.ConnectionStrings["MySqlConn"].ConnectionString;

            using (MySqlConnection conn = new MySqlConnection(constr))
            {
                conn.Open();

                string sql1 = "insert into books1 (BookTitle, Author, Status ) values ( @t1, @a, '')";
                MySqlCommand cmd1 = new MySqlCommand(sql1, conn);
                cmd1.Parameters.AddWithValue("@t1", BookTitle);
                cmd1.Parameters.AddWithValue("@a", Author);
                cmd1.ExecuteNonQuery();

                long bookId = cmd1.LastInsertedId;

                string sql2 = "insert into status (bookId , Status) values (@id,@sta)";
                MySqlCommand cmd2 = new MySqlCommand(sql2, conn);
                cmd2.Parameters.AddWithValue("@id", bookId);
                cmd2.Parameters.AddWithValue("@sta", Status);
                cmd2.ExecuteNonQuery();

                Response.Write("successfully");
                b1.Text = "";
                a1.Text = "";
                s1.Text = "";


                conn.Close();

            }
        }
    }
}