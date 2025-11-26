<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="WebApplication3.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="Label1" runat="server" Text="Enter Data"></asp:Label>
            <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox><br><br>
            <asp:Button ID="Button1" runat="server" Text="Add" OnClick="Button1_Click" /><br><br>
            <asp:Label ID="Label2" runat="server" Text=""></asp:Label><br><br>
             <asp:ListBox ID="ListBox1" runat="server" SelectionMode="Multiple"></asp:ListBox><br><br>
            <asp:Button ID="Button2" runat="server" Text="Count" OnClick="Button2_Click" />
            <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox><br><br>
            <asp:Label ID="Label3" runat="server" Text=""></asp:Label><br><br>
            <asp:Button ID="Button3" runat="server" Text="Selected item" OnClick="Button3_Click" />
            <asp:TextBox ID="txtselect" runat="server"></asp:TextBox> <br><br>
             <asp:Button ID="Button4" runat="server" Text="Remove By Text" OnClick="Button4_Click" />
            <asp:Button ID="Button5" runat="server" Text="Remove By Index" OnClick="Button5_Click" />
            <asp:Button ID="Button6" runat="server" Text="Delete and Move" OnClick="Button6_Click" />
            
            <asp:ListBox ID="ListBox2" runat="server" SelectionMode="Multiple"></asp:ListBox>
        </div>
    </form>
</body>

</html>
