using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using MySql.Data.MySqlClient;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication8
{
    public partial class WebForm3 : System.Web.UI.Page
    {
        MySqlConnection con = new MySqlConnection(ConfigurationManager.ConnectionStrings["MySqlConn"].ConnectionString);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string id = Request.QueryString["id"];
                if (!string.IsNullOrEmpty(id))
                    ShowBook(id);
                else
                    NOTFOUND.Text = "No book selected.";
            }
        }
        void ShowBook(string id)
        {
            MySqlDataAdapter da = new MySqlDataAdapter("SELECT * FROM books1 WHERE id=" + id, con);
            DataTable dt = new DataTable();
            da.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                id1.Text = dt.Rows[0]["id"].ToString();
                booktitle.Text = dt.Rows[0]["BookTitle"].ToString();
                author.Text = dt.Rows[0]["Author"].ToString();
                status.Text = dt.Rows[0]["Status"].ToString();
            }
            else
            {
                NOTFOUND.Text = "Book not found!";
            }
        }
    }
}