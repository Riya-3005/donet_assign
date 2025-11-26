<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ragister.aspx.cs" Inherits="WebApplication7.ragister" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            name:<asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
            <asp:RequiredFieldValidator runat="server" ControlToValidate="TextBox1" ErrorMessage="Name required" ForeColor="Red" /><br><br>

            contact no:<asp:TextBox ID="TextBox2" runat="server"></asp:TextBox><br /><br />

            email:<asp:TextBox ID="TextBox3" runat="server"></asp:TextBox>
            <asp:RequiredFieldValidator runat="server" ControlToValidate="TextBox3" ErrorMessage="email required" ForeColor="Red" /><br><br>

            birthdate:<asp:TextBox ID="TextBox4" runat="server"></asp:TextBox>
            <asp:RequiredFieldValidator runat="server" ControlToValidate="TextBox4" ErrorMessage="date required" ForeColor="Red" /><br><br>

            <asp:Button ID="Button1" runat="server" Text="ragister" OnClick="Button1_Click" />

        </div>
    </form>
</body>
</html>
