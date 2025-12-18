<%@ Page Title="" Language="C#" MasterPageFile="~/View/Navbar.Master" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="ProjectPSD.View.Profile" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:Table ID="ProfileTable" runat="server">
        <asp:TableRow>
            <asp:TableCell><strong>User ID:</strong></asp:TableCell>
            <asp:TableCell id="UserIDCell"></asp:TableCell>
        </asp:TableRow>

        <asp:TableRow>
            <asp:TableCell><strong>User Name:</strong></asp:TableCell>
            <asp:TableCell id="UserNameCell"></asp:TableCell>
        </asp:TableRow>

        <asp:TableRow>
            <asp:TableCell><strong>User Email:</strong></asp:TableCell>
            <asp:TableCell id="UserEmailCell"></asp:TableCell>
        </asp:TableRow>

        <asp:TableRow>
            <asp:TableCell><strong>User Gender:</strong></asp:TableCell>
            <asp:TableCell id="UserGenderCell"></asp:TableCell>
        </asp:TableRow>
    </asp:Table>

    <div runat="server" ID="EditSection" style="display:none">
        <div>
            <asp:Label ID="UsernameLabel" runat="server" Text="Username"></asp:Label>
            <asp:TextBox ID="UsernameTextBox" runat="server"></asp:TextBox>
        </div>

        <div>
            <asp:Label ID="UseremailLabel" runat="server" Text="Email"></asp:Label>
            <asp:TextBox ID="UseremailTextBox" runat="server"></asp:TextBox>
        </div>

        <div>
            <asp:Label ID="GenderLabel" runat="server" Text="Gender"></asp:Label>
            <asp:RadioButton ID="MaleRadioButton" runat="server" Text="Male" GroupName="Gender"/>
            <asp:RadioButton ID="FemaleRadioButton" runat="server" Text="Female" GroupName="Gender" />
        </div>
    </div>

    <asp:Button ID="EditButton" runat="server" Text="Edit" OnClick="EditButton_Click"/>
    <asp:Label ID="ProfileErrorLabel" runat="server" Text="" ForeColor="Red"></asp:Label>

    <br />

    <div runat="server" id="ChangePasswordSection" style="display:none">
        <div>
            <asp:Label ID="OldPasswordLabel" runat="server" Text="Old Password"></asp:Label>
            <asp:TextBox ID="OldPasswordTextBox" runat="server"></asp:TextBox>
        </div>

        <div>
            <asp:Label ID="NewPasswordLabel" runat="server" Text="New Password"></asp:Label>
            <asp:TextBox ID="NewPasswordTextBox" runat="server"></asp:TextBox>
        </div>

        <div>
            <asp:Label ID="ConfirmPasswordLabel" runat="server" Text="ConfirmPassword"></asp:Label>
            <asp:TextBox ID="ConfirmPasswordTextBox" runat="server"></asp:TextBox>
        </div>
    </div>

    <asp:Button ID="ChangePasswordButton" runat="server" Text="Change Password" OnClick="ChangePasswordButton_Click"/>
    <asp:Label ID="ErrPasswordLabel" runat="server" Text="" ForeColor="Red"></asp:Label>
</asp:Content>
