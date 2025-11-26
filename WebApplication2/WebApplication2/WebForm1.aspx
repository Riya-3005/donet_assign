<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="WebApplication2.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="Label1" runat="server" Text="ROLL.NO: "></asp:Label>
            <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" 
                 ControlToValidate="TextBox1" ErrorMessage="roll no required"
                ForeColor="Red"  Display="Dynamic"></asp:RequiredFieldValidator>
            <br /><br />
            
            <asp:Label ID="Label2" runat="server" Text="Name: "></asp:Label>
            <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
            <br />
            
            <asp:Label ID="Label3" runat="server" Text="sub_1: "></asp:Label>
            <asp:TextBox ID="TextBox3" runat="server"></asp:TextBox>
            <asp:RangeValidator ID="RangeValidator1" runat="server" 
                ControlToValidate="TextBox3"
                MaximummValue="35" Type="Integer" 
                ErrorMessage="must be 35  pass "
                ForColor="red"
                ></asp:RangeValidator>
            <br />

            <asp:Label ID="Label4" runat="server" Text="sub_2:"></asp:Label>
            <asp:TextBox ID="TextBox4" runat="server"></asp:TextBox>
            <asp:RangeValidator ID="RangeValidator2" runat="server" 
                 ControlToValidate="TextBox1"
                MaximummValue="35" Type="Integer" ErrorMessage="must be 35 valid"
               ForeColor="Red"   ></asp:RangeValidator>
            <br />

            <asp:Label ID="Label5" runat="server" Text="sub_3: "></asp:Label>
            <asp:TextBox ID="TextBox5" runat="server"></asp:TextBox>
            <asp:RangeValidator ID="RangeValidator3" runat="server" 
                ControlToValidate="TextBox5"
             MaximummValue="35" Type="Integer" ErrorMessage="must be 35"
                  ForColor="red"></asp:RangeValidator>
            <br />

            <asp:Label ID="Label6" runat="server" Text="sub_4: "></asp:Label>
            <asp:TextBox ID="TextBox6" runat="server"></asp:TextBox>
<asp:RangeValidator ID="RangeValidator4" runat="server" 
    ControlToValidate="TextBox6"
    MaximumValue="100"
    Type="Integer"
    ErrorMessage="Marks must be 35"
    ForeColor="Red">
</asp:RangeValidator>
            <br />

            <asp:Label ID="Label7" runat="server" Text="sub_5: "></asp:Label>
            <asp:TextBox ID="TextBox7" runat="server"></asp:TextBox>
<asp:RangeValidator ID="RangeValidator5" runat="server" 
    ControlToValidate="TextBox7"
   MaximummValue="35" Type="Integer" ErrorMessage="must be 35"
   ForColor="red" ></asp:RangeValidator>
            <br />

           <asp:Button ID="Button1" runat="server" Text="Calculate" OnClick="Button1_Click" />
<asp:CustomValidator ID="CustomValidator1" runat="server" 
    OnServerValidate="CustomValidator1_ServerValidate" 
    ErrorMessage="All subjects must be >= 35 to pass" 
    ForeColor="Red">
</asp:CustomValidator>

<br /><br />

            <asp:Label ID="Label8" runat="server" Text="Label"></asp:Label>


        </div>
    </form>
</body>
</html>
