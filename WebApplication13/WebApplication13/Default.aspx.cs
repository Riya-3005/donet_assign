using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;

namespace WebApplication13
{
    public partial class Default : System.Web.UI.Page
    {
        private List<string> Cart
        {
            get
            {
                if (Session["cart"] == null)
                    Session["cart"] = new List<string>();
                return (List<string>)Session["cart"];
            }
            set
            {
                Session["cart"] = value;
            }
        }

       
        private int Total
        {
            get
            {
                if (Session["total"] == null)
                    Session["total"] = 0;
                return (int)Session["total"];
            }
            set
            {
                Session["total"] = value;
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                
                pnlProducts.Visible = true;
                pnlCart.Visible = false;
                pnlCheckout.Visible = false;

              
                lblMessage.Text = "";
                lblConfirm.Text = "";
                lblTotal.Text = "Total: ₹" + Total;
            }
        }

        protected void btnAddApple_Click(object sender, EventArgs e)
        {
            int qty = 1;
            if (!int.TryParse(txtAppleQty.Text, out qty) || qty < 1) qty = 1;

            int price = 10 * qty;
            Cart.Add("Apple x" + qty + " = ₹" + price);
            Total += price;
            lblMessage.Text = "Apple added to cart.";
        }

        protected void btnAddBanana_Click(object sender, EventArgs e)
        {
            int qty = 1;
            if (!int.TryParse(txtBananaQty.Text, out qty) || qty < 1) qty = 1;

            int price = 5 * qty;
            Cart.Add("Banana x" + qty + " = ₹" + price);
            Total += price;
            lblMessage.Text = "Banana added to cart.";
        }

        protected void btnContinue_Click(object sender, EventArgs e)
        {
            pnlCart.Visible = false;
            pnlCheckout.Visible = false;
            pnlProducts.Visible = true;
        }

        protected void btnCheckout_Click(object sender, EventArgs e)
        {
            pnlCart.Visible = false;
            pnlProducts.Visible = false;
            pnlCheckout.Visible = true;
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            pnlCheckout.Visible = false;
            pnlCart.Visible = true;
            pnlProducts.Visible = false;
        }

        protected void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            lblConfirm.Text = "Order placed successfully! Thank you " + txtName.Text + ". Total: ₹" + Total;

            
            Cart.Clear();
            Total = 0;

           
            lstCart.Items.Clear();
            lblTotal.Text = "Total: ₹" + Total;
        }

        protected void btnViewCart_Click(object sender, EventArgs e)
        {
            pnlProducts.Visible = false;
            pnlCart.Visible = true;
            pnlCheckout.Visible = false;

            lstCart.Items.Clear();
            foreach (var item in Cart)
                lstCart.Items.Add(item);
            lblTotal.Text = "Total: ₹" + Total;
        }
    }
}