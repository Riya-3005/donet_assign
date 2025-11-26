<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="WebApplication13.Default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Panel ID="pnlProducts" runat="server">
            <h2>Products</h2>
            <asp:Label ID="lblMessage" runat="server" ForeColor="Green"></asp:Label><br />

            <asp:Label runat="server" Text="Apple - ₹10"></asp:Label><br />
            Quantity: <asp:TextBox ID="txtAppleQty" runat="server" Text="1" Width="40"></asp:TextBox><br />
            <asp:Button ID="btnAddApple" runat="server" Text="Add Apple" OnClick="btnAddApple_Click" /><br /><br />

            <asp:Label runat="server" Text="Banana - ₹5"></asp:Label><br />
            Quantity: <asp:TextBox ID="txtBananaQty" runat="server" Text="1" Width="40"></asp:TextBox><br />
            <asp:Button ID="btnAddBanana" runat="server" Text="Add Banana" OnClick="btnAddBanana_Click" /><br /><br />

            <asp:Button ID="btnViewCart" runat="server" Text="View Cart" OnClick="btnViewCart_Click" />
        </asp:Panel>

            <asp:Panel ID="pnlCart" runat="server" Visible="false">
            <h2>Your Cart</h2>
            <asp:BulletedList ID="lstCart" runat="server"></asp:BulletedList>
            <asp:Label ID="lblTotal" runat="server" Text="Total: ₹0"></asp:Label><br /><br />
            <asp:Button ID="btnContinue" runat="server" Text="Continue Shopping" OnClick="btnContinue_Click" />
            <asp:Button ID="btnCheckout" runat="server" Text="Checkout" OnClick="btnCheckout_Click" />
        </asp:Panel>

             <asp:Panel ID="pnlCheckout" runat="server" Visible="false">
            <h2>Checkout</h2>
            <asp:Label runat="server" Text="Name: "></asp:Label>
            <asp:TextBox ID="txtName" runat="server"></asp:TextBox><br />
            <asp:Label runat="server" Text="Address: "></asp:Label>
            <asp:TextBox ID="txtAddress" runat="server" TextMode="MultiLine" Rows="3"></asp:TextBox><br />
            <asp:Label runat="server" Text="Payment Method: "></asp:Label>
            <asp:DropDownList ID="ddlPayment" runat="server">
                <asp:ListItem>Credit Card</asp:ListItem>
                <asp:ListItem>Debit Card</asp:ListItem>
                <asp:ListItem>Cash on Delivery</asp:ListItem>
            </asp:DropDownList><br /><br />
            <asp:Button ID="btnBack" runat="server" Text="Back to Cart" OnClick="btnBack_Click" />
            <asp:Button ID="btnPlaceOrder" runat="server" Text="Place Order" OnClick="btnPlaceOrder_Click" /><br /><br />
            <asp:Label ID="lblConfirm" runat="server" ForeColor="Green"></asp:Label>
        </asp:Panel>

        </div>
    </form>
</body>
</html>
