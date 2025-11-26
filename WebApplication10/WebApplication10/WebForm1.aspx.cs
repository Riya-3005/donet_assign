using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using MySql.Data.MySqlClient;

namespace WebApplication1
{
    public partial class Employee : System.Web.UI.Page
    {
        MySqlConnection con = new MySqlConnection(
            ConfigurationManager.ConnectionStrings["MySqlConn"].ConnectionString);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadGrid();
        }

        void LoadGrid()
        {
            string query = "SELECT * FROM employee";
            MySqlDataAdapter da = new MySqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }

        protected void btnInsert_Click(object sender, EventArgs e)
        {
            string query = "INSERT INTO employee (Name, Department_Id, Salary) VALUES (@n,@d,@s)";
            MySqlCommand cmd = new MySqlCommand(query, con);
            cmd.Parameters.AddWithValue("@n", txtName.Text);
            cmd.Parameters.AddWithValue("@d", txtDept.Text);
            cmd.Parameters.AddWithValue("@s", txtSalary.Text);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            lblResult.Text = " Employee Inserted!";
            LoadGrid();
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            string query = "UPDATE employee SET Name=@n, Department_Id=@d, Salary=@s WHERE EmpId=@id";
            MySqlCommand cmd = new MySqlCommand(query, con);
            cmd.Parameters.AddWithValue("@id", GridView1.SelectedValue);
            cmd.Parameters.AddWithValue("@n", txtName.Text);
            cmd.Parameters.AddWithValue("@d", txtDept.Text);
            cmd.Parameters.AddWithValue("@s", txtSalary.Text);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            lblResult.Text = " Employee Updated!";
            LoadGrid();
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            string query = "DELETE FROM employee WHERE EmpId=@id";
            MySqlCommand cmd = new MySqlCommand(query, con);
            cmd.Parameters.AddWithValue("@id", GridView1.SelectedValue);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            lblResult.Text = " Employee Deleted!";
            LoadGrid();
        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow row = GridView1.SelectedRow;
            txtName.Text = row.Cells[1].Text;
            txtDept.Text = row.Cells[2].Text;
            txtSalary.Text = row.Cells[3].Text;
        }

        protected void btnHighest_Click(object sender, EventArgs e)
        {
            string query = "SELECT Name FROM employee ORDER BY Salary DESC LIMIT 1";
            MySqlCommand cmd = new MySqlCommand(query, con);
            con.Open();
            string name = cmd.ExecuteScalar()?.ToString();
            con.Close();
            lblResult.Text = " Highest Paid Employee: " + name;
        }

        protected void btnAvgSalary_Click(object sender, EventArgs e)
        {
            string query = "SELECT AVG(Salary) FROM employee";
            MySqlCommand cmd = new MySqlCommand(query, con);
            con.Open();
            object avg = cmd.ExecuteScalar();
            con.Close();
            lblResult.Text = "Average Salary: " + avg.ToString();
        }

        protected void btnDeptCount_Click(object sender, EventArgs e)
        {
            string query = "SELECT Department_Id, COUNT(*) AS EmpCount FROM employee GROUP BY Department_Id";
            MySqlDataAdapter da = new MySqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            GridView1.DataSource = dt;
            GridView1.DataBind();
            lblResult.Text = " Department-wise Employee Count:";
        }
    }
}
