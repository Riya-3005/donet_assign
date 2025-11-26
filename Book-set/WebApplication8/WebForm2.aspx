<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm2.aspx.cs" Inherits="WebApplication8.WebForm2" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
             <h1>BOOK LIST</h1>
 Search Book: 
 <asp:TextBox ID="SEARCH" runat="server" placeholder="Enter Title or Author"></asp:TextBox>
 <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" /><br /><br />

 <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" DataKeyNames="id"
     OnSelectedIndexChanged="GridView1_SelectedIndexChanged">
     <Columns>
         <asp:BoundField DataField="BookTitle" HeaderText="Book Title" />
         <asp:BoundField DataField="Author" HeaderText="Author" />
         <asp:BoundField DataField="Status" HeaderText="Status" />
         <asp:CommandField ShowSelectButton="True" SelectText="View Details" />
     </Columns>
 </asp:GridView>
        </div>
    </form>
</body>
</html>
