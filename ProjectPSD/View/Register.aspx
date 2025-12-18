<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="ProjectPSD.View.Register" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h1>REGISTER</h1>
            <div>
                <asp:Label ID="UsernameLabel" runat="server" Text="Username"></asp:Label>
                <asp:TextBox ID="UsernameTextBox" runat="server"></asp:TextBox>
            </div>

            <div>
                <asp:Label ID="UseremailLabel" runat="server" Text="Email"></asp:Label>
                <asp:TextBox ID="UseremailTextBox" runat="server"></asp:TextBox>
            </div>

            <div>
                <asp:Label ID="PasswordLabel" runat="server" Text="Password"></asp:Label>
                <asp:TextBox ID="PasswordTextBox" runat="server"></asp:TextBox>
            </div>

            <div>
                <asp:Label ID="ConfirmPasswordLabel" runat="server" Text="ConfirmPassword"></asp:Label>
                <asp:TextBox ID="ConfirmPasswordTextBox" runat="server"></asp:TextBox>
            </div>

            <div>
                <asp:Label ID="GenderLabel" runat="server" Text="Gender"></asp:Label>
                <asp:RadioButton ID="MaleRadioButton" runat="server" Text="Male" GroupName="Gender" Checked="true"/>
                <asp:RadioButton ID="FemaleRadioButton" runat="server" Text="Female" GroupName="Gender" />
            </div>

            <div>
                <asp:Label ID="DOBLabel" runat="server" Text="Date Of Birth"></asp:Label>
                <asp:Calendar ID="DOBCalendar" runat="server"></asp:Calendar>
            </div>

            <div>
                <asp:Button ID="RegisterButton" runat="server" Text="Register" OnClick="RegisterButton_Click"/>
                <br />
                <a href="Login.aspx">Back to Login</a>
                <br />
                <asp:Label ID="ErrorLabel" runat="server" Text="" ForeColor="Red"></asp:Label>
            </div>
        </div>
    </form>
</body>
</html>
