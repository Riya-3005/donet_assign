<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="WebApplication1.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="Label1" runat="server" Text="gender: "></asp:Label>
            <asp:RadioButton ID="RadioButton1" runat="server" GroupName="gender" Text="male"/>
            <asp:RadioButton ID="RadioButton2" runat="server" GroupName="gender" Text="female"/>
            <br />

            <asp:Label ID="Label2" runat="server" Text="hobby: "></asp:Label>
            <asp:RadioButton ID="RadioButton3" runat="server" GroupName="hobby" Text="reading"/>
            <asp:RadioButton ID="RadioButton4" runat="server" GroupName="hobby" Text="travel"/>
            <br />
            <asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click" /><br />
            <asp:Label ID="Label3" runat="server" Text="Label"></asp:Label>
        </div>
    </form>
</body>
</html>
