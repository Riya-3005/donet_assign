<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="WebApplication4.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="Label1" runat="server" Text="gender"></asp:Label><br />
           
            <asp:RadioButton ID="RadioButton1" runat="server" GroupName="gender" Text="male" /><br />
            <asp:RadioButton ID="RadioButton2" runat="server" GroupName="gender" Text="female" /><br />
            <asp:Button ID="Button1" runat="server" Text="data" OnClick="Button1_Click" />
             <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>

        </div>
    </form>
</body>
</html>
