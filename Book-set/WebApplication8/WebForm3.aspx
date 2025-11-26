<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm3.aspx.cs" Inherits="WebApplication8.WebForm3" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
                       <h2>BOOK DETAILS </h2>
            <asp:Label ID="id1" runat="server" Text="Label"></asp:Label></br>
            <asp:Label ID="booktitle" runat="server" Text="Label"></asp:Label></br>
            <asp:Label ID="author" runat="server" Text="Label"></asp:Label></br>
            <asp:Label ID="status" runat="server" Text="Label"></asp:Label></br>
            <asp:Label ID="NOTFOUND" runat="server" Text="Label"></asp:Label>
            <asp:HyperLink ID="H1" runat="server" NavigateUrl="WebForm2.aspx">BACK TO FORM </asp:HyperLink>

        </div>
    </form>
</body>
</html>
