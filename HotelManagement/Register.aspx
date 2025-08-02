<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="HotelManagement.Register" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>User Registration</title>
    <style>
        body{
            background-color:mediumaquamarine;
           }
        .center-container {
            display: flex;
            justify-content: center;
            align-items: center;
            flex-direction: column;
            padding: 30px;
        }
        table {
            border-spacing: 15px;
        }
        h1 {
            text-align: center;
        }
    </style>
</head>
<body >
    <form id="form1" runat="server">
        <div class="center-container">
            <h1>NEW USER REGISTRATION</h1>
            <table>
                <tr>
                    <td><asp:Label ID="Label1" runat="server" Text="First Name:" Font-Bold="True" /></td>
                    <td><asp:TextBox ID="TextBox1" runat="server" Width="200px" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="TextBox1" ErrorMessage="please firstname can't be empty" ForeColor="Red"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td><asp:Label ID="Label2" runat="server" Text="Last Name:" Font-Bold="True" /></td>
                    <td><asp:TextBox ID="TextBox2" runat="server" Width="200px" /></td>
                </tr>
                <tr>
                    <td><asp:Label ID="Label3" runat="server" Text="Username:" Font-Bold="True" /></td>
                    <td><asp:TextBox ID="TextBox3" runat="server" Width="200px" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="TextBox3" ErrorMessage="Username already exit" ForeColor="Red"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td><asp:Label ID="Label4" runat="server" Text="Gender:" Font-Bold="True" /></td>
                    <td>
                        <asp:RadioButton ID="RadioButton1" runat="server" Text="Male" GroupName="a" />
                        <asp:RadioButton ID="RadioButton2" runat="server" Text="Female" GroupName="a" />
                        <asp:RadioButton ID="RadioButton3" runat="server" Text="Others" GroupName="a" />
                    </td>
                </tr>
                <tr>
                    <td><asp:Label ID="Label5" runat="server" Text="Password:" Font-Bold="True" /></td>
                    <td>
                        <asp:TextBox ID="TextBox4" runat="server" TextMode="Password" Width="200px" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="TextBox4" ErrorMessage="Password can't be null" ForeColor="Red" />
                    </td>
                </tr>
                <tr>
                    <td><asp:Label ID="Label6" runat="server" Text="Confirm Password:" Font-Bold="True" /></td>
                    <td>
                        <asp:TextBox ID="TextBox5" runat="server" TextMode="Password" Width="200px" />
                        <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToValidate="TextBox5" ControlToCompare="TextBox4" ErrorMessage="Please enter correct password" ForeColor="Red" />
                    </td>
                </tr>
                <tr>
                    <td><asp:Label ID="Label7" runat="server" Text="Email:" Font-Bold="True" /></td>
                    <td><asp:TextBox ID="TextBox6" runat="server" Width="200px" TextMode="Email" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="TextBox6" ErrorMessage="invalid email" ForeColor="Red"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td><asp:Label ID="Label8" runat="server" Text="Phone:" Font-Bold="True" /></td>
                    <td><asp:TextBox ID="TextBox7" runat="server" Width="200px" />
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="TextBox7" ErrorMessage="Invalid phone number" ForeColor="Red" ValidationExpression="^[6-9]\d{9}$"></asp:RegularExpressionValidator>
                    </td>
                </tr>
                <tr>
                    <td><asp:Label ID="Label9" runat="server" Text="Address:" Font-Bold="True" /></td>
                    <td><asp:TextBox ID="TextBox8" runat="server" TextMode="MultiLine" Width="200px" Rows="3" /></td>
                </tr>
                <tr>
                    <td><asp:Label ID="Label10" runat="server" Text="Age:" Font-Bold="True" /></td>
                    <td>
                        <asp:TextBox ID="TextBox9" runat="server" Width="200px" />
                        <asp:RangeValidator ID="RangeValidator1" runat="server" ControlToValidate="TextBox9" MinimumValue="18" MaximumValue="80" ErrorMessage="Age must be between 18 and 80" ForeColor="Red" />
                    </td>
                </tr>
                <tr>
                    <td><asp:Label ID="Label11" runat="server" Text="Languages:" Font-Bold="True" /></td>
                    <td>
                        <asp:CheckBox ID="CheckBox1" runat="server" Text="Telugu" />
                        <asp:CheckBox ID="CheckBox2" runat="server" Text="Hindi" />
                        <asp:CheckBox ID="CheckBox3" runat="server" Text="English" />
                        <asp:CheckBox ID="CheckBox4" runat="server" Text="Tamil" />
                        <asp:CheckBox ID="CheckBox5" runat="server" Text="Kannada" />
                    </td>
                </tr>
                <tr>
                    <td><asp:Label ID="Label12" runat="server" Text="Country:" Font-Bold="True" /></td>
                    <td>
                        <asp:DropDownList ID="DropDownList1" runat="server">
                            <asp:ListItem Text="---Select---" Value="" />
                            <asp:ListItem Value="IND">India</asp:ListItem>
                            <asp:ListItem Value="BAN">Bangladesh</asp:ListItem>
                            <asp:ListItem Value="AUS">Australia</asp:ListItem>
                            <asp:ListItem Value="NZ">New Zealand</asp:ListItem>
                            <asp:ListItem Value="PAK">Pakistan</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" style="text-align:center">
                        <asp:Button ID="Button1" runat="server" Text="Register" OnClick="Button1_Click" />
                        <br />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                       
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
