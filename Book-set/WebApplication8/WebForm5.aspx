<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm5.aspx.cs" Inherits="WebApplication8.WebForm5" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
              <h1> admine datbase </h1>
BookTitle: <asp:TextBox ID="b1" runat="server"></asp:TextBox><br />
  Author: <asp:TextBox ID="a1" runat="server"></asp:TextBox><br />
  Status: <asp:TextBox ID="s1" runat="server"></asp:TextBox><br />
  <asp:Button  ID="ADD1" runat="server" Text="Button" OnClick="ADD1_Click" /> 
       
        </div>
    </form>
</body>
</html>
