<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="WebApplication11.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
            <asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click" /><br />

            <asp:Label ID="Label1" runat="server"></asp:Label><br />

              <asp:ListBox ID="lstSource" runat="server" SelectionMode="Multiple" Width="200px"></asp:ListBox>
            <asp:Button ID="Button2" runat="server" Text="Button" OnClick="Button2_Click" /><br />

            <asp:ListBox ID="ListBox2" runat="server" SelectionMode="Multiple" Width="200px"></asp:ListBox><br />

            <asp:Label ID="Label2" runat="server" Text="Label"></asp:Label>
        </div>
    </form>
</body>
</html>
