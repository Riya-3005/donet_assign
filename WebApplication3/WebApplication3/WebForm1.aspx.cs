using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication3
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
           
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
             
            if (TextBox1.Text == ""){
                Label2.Text = "please enter data";
            }
            if (ListBox1.Items.FindByText(TextBox1.Text)!=null)
            {
                Label2.Text = "item already in list";
            }
            else
            {
                ListBox1.Items.Add(TextBox1.Text);
                TextBox1.Text = "";
                Label2.Text = "data entered";
            }
           
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            TextBox2.Text = ListBox1.Items.Count.ToString();
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
           
            if (ListBox1.Text == "")
            {
                Label3.Text = "please select item";
            }
            else
            {
                txtselect.Text = ListBox1.SelectedItem.Text;
                Label3.Text = "";
            }
                
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            ListBox1.Items.Remove(ListBox1.SelectedItem.Text);
        }

        protected void Button5_Click(object sender, EventArgs e)
        {
            ListBox1.Items.RemoveAt(ListBox1.SelectedIndex);
        }

        protected void Button6_Click(object sender, EventArgs e)
        {
            for(int i=ListBox1.Items.Count-1; i>=0; i--)
            {
                if (ListBox1.Items[i].Selected)
                {
                    ListBox2.Items.Add(ListBox1.Items[i]);
                    ListBox1.Items.RemoveAt(i);
                   
               
                }
            }
        }
    }
}