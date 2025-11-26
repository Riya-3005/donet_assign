using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication11
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string item = TextBox1.Text.Trim();
            Label1.Text = "";

            if (string.IsNullOrEmpty(item))
            {
                Label1.Text = "Please enter an item.";
                return;
            }

            
            if (lstSource.Items.FindByText(item) != null)
            {
                Label1.Text = "Item already in the listbox.";
                return;
            }

            lstSource.Items.Add(item);
            TextBox1.Text = "";
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            if (lstSource.GetSelectedIndices().Length == 0)
            {
                Label2.Text = "No items selected to move.";
                return;
            }

            ListBox2.Items.Clear();
            string selectedItems = "";

            foreach (ListItem item in lstSource.Items)
            {
                if (item.Selected)
                {
                    
                    ListBox2.Items.Add(item.Text);
                    selectedItems += item.Text + ", ";
                }
            }

            if (selectedItems.Length > 0)
                selectedItems = selectedItems.Substring(0, selectedItems.Length - 2); 

            Label2.Text = "Selected Items: " + selectedItems;
        
          }
    }
}