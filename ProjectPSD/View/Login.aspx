<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="ProjectPSD.View.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h1>LOGIN</h1>
            <div>
                <asp:Label ID="UsernameLabel" runat="server" Text="Username"></asp:Label>
                <asp:TextBox ID="UsernameTextBox" runat="server"></asp:TextBox>
            </div>

            <div>
                <asp:Label ID="PasswordLabel" runat="server" Text="Password"></asp:Label>
                <asp:TextBox ID="PasswordTextBox" runat="server"></asp:TextBox>
            </div>

            <div>
                <asp:Button ID="LoginButton" runat="server" Text="Login" OnClick="LoginButton_Click"/>
                <br />
                <a href="Register.aspx">Register Here</a>
                <br />
                <asp:Label ID="ErrorLabel" runat="server" Text="" ForeColor="Red"></asp:Label>
            </div>
        </div>
    </form>
</body>
</html>
