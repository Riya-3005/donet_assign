<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="WebApplication1.Employee" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Employee Management</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h2>Employee Management</h2>

            <!-- GridView -->
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="True"
                DataKeyNames="EmpId" OnSelectedIndexChanged="GridView1_SelectedIndexChanged">
            </asp:GridView>

            <br />

            <asp:Label runat="server" Text="Name: "></asp:Label>
            <asp:TextBox ID="txtName" runat="server"></asp:TextBox><br /><br />

            <asp:Label runat="server" Text="Department Id: "></asp:Label>
            <asp:TextBox ID="txtDept" runat="server"></asp:TextBox><br /><br />

            <asp:Label runat="server" Text="Salary: "></asp:Label>
            <asp:TextBox ID="txtSalary" runat="server"></asp:TextBox><br /><br />

            <!-- CRUD Buttons -->
            <asp:Button ID="btnInsert" runat="server" Text="Insert" OnClick="btnInsert_Click" />
            <asp:Button ID="btnUpdate" runat="server" Text="Update" OnClick="btnUpdate_Click" />
            <asp:Button ID="btnDelete" runat="server" Text="Delete" OnClick="btnDelete_Click" /><br /><br />

            <!-- Query Buttons -->
            <asp:Button ID="btnHighest" runat="server" Text="Highest Paid Employee" OnClick="btnHighest_Click" />
            <asp:Button ID="btnAvgSalary" runat="server" Text="Average Salary" OnClick="btnAvgSalary_Click" />
            <asp:Button ID="btnDeptCount" runat="server" Text="Department Wise Count" OnClick="btnDeptCount_Click" /><br /><br />

            <!-- Output Label -->
            <asp:Label ID="lblResult" runat="server" Text=""></asp:Label>
        </div>
    </form>
</body>
</html>
