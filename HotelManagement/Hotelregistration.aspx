<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Hotelregistration.aspx.cs" Inherits="HotelManagement.Hotelregistration" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
    <style>
        body{
            background-color:burlywood;
        }
    </style>
<body>
    
    <form id="form1" runat="server">
        <div>
            <h1 style="text-align:center" > Welcome to hotel registration</h1>
        </div>
    <div style="text-align:center">
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:Label ID="Label1" runat="server" Font-Bold="True" Text="Username:"></asp:Label>
        
        &nbsp;<asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="TextBox1" ErrorMessage="Username must be fill!!" ForeColor="Red"></asp:RequiredFieldValidator>
        <p>

            <asp:Label ID="Label2" runat="server" Font-Bold="True" Text="Room Type:"></asp:Label>
            &nbsp;<asp:RadioButton ID="RadioButton1" runat="server" Text="Delux" GroupName="a" CausesValidation="True" />
            <asp:RadioButton ID="RadioButton2" runat="server" Text="Ordinary" GroupName="a" CausesValidation="True" />
        </p>

    </div>
        <div style="text-align:center">
            <p>

            <asp:Label ID="Label3" runat="server" Font-Bold="True" Text="Amenties     :"></asp:Label>

            &nbsp;

            <asp:CheckBox ID="CheckBox1" runat="server" Text="AC" />

            <asp:CheckBox ID="CheckBox2" runat="server" Text="Computer" />
        </p>
        <asp:Button ID="Button1" runat="server" Font-Bold="True" Text="Booked" OnClick="Button1_Click" />
        <br />
        <asp:Label ID="Label4" runat="server" ForeColor="Green" />

    </div>
    </form>
</body>
</html>
