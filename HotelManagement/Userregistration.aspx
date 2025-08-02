<%@ Page Title="" Language="C#" MasterPageFile="~/Home.Master" AutoEventWireup="true" CodeBehind="Userregistration.aspx.cs" Inherits="HotelManagement.Userregistration" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        body {
            background-image: url('images/Hotel1.jpg');
            background-size: cover;
            background-repeat: no-repeat;
            background-attachment: fixed;
            background-position: center;
            font-family: Arial, sans-serif;
        }

        .form-container {
            max-width: 400px;
            margin: 100px auto;
            padding: 30px;
            border-radius: 10px;
            display: flex;
            flex-direction: column;
            gap: 20px;
        }

        .form-group {
            display: flex;
            flex-direction: column;
        }

        .form-label {
            font-weight: bold;
            margin-bottom: 5px;
            color:black; 
        }

        .form-error {
            color: red;
            font-size: small;
        }

        .form-button {
            text-align: center;
        }

        .form-button input {
            margin: 0 10px;
        }

        input[type="text"], input[type="password"], .aspNetDisabled {
            height: 30px;
            border-radius: 5px;
            border: 1px solid #ccc;
            padding: 5px;
            font-size: 14px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form id="form2" runat="server">
        <div class="form-container">
            <div class="form-group">
                <asp:Label ID="Label1" runat="server" CssClass="form-label" Text="Username:" Font-Bold="True" />
                <asp:TextBox ID="TextBox1" runat="server" Width="100%" />
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" 
                    ControlToValidate="TextBox1" ErrorMessage="Username can't be empty!!" 
                    CssClass="form-error" Display="Dynamic" />
            </div>

            <div class="form-group">
                <asp:Label ID="Label2" runat="server" CssClass="form-label" Text="Password:" Font-Bold="True" />
                <asp:TextBox ID="TextBox2" runat="server" TextMode="Password" Width="100%" />
                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" 
                    ControlToValidate="TextBox2" ErrorMessage="Password required!!" 
                    CssClass="form-error" Display="Dynamic" />
            </div>

            <div class="form-button">
                <asp:Button ID="Button1" runat="server" Text="Login" OnClick="Button1_Click" Width="100px" Height="41px" Backcolor="Green" />
                <asp:Button ID="Button2" runat="server" Text="New User Register" OnClick="Button2_Click"
                    CausesValidation="False" Width="160px" Height="39px" BackColor="Green" />
            </div>

            <asp:Label ID="Label9" runat="server" CssClass="form-error" />
        </div>
    </form>
</asp:Content>
