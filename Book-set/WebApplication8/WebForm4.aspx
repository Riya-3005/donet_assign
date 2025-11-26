<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm4.aspx.cs" Inherits="WebApplication8.WebForm4" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h1>admine page</h1>
username:<asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
password:<asp:TextBox ID="TextBox2" runat="server"></asp:TextBox></br>
<asp:Label ID="lab1" runat="server" Text="Label"></asp:Label>
<asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click1"/>
      
        </div>
    </form>
</body>
</html>
