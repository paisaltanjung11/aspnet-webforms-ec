<%@ Page Title="" Language="C#" MasterPageFile="~/View/Navbar.Master" AutoEventWireup="true" CodeBehind="EditCard.aspx.cs" Inherits="ProjectPSD.View.EditCard" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h1>Update Card</h1>
    <div>
        <asp:Label ID="CardNameLabel" runat="server" Text="Card Name"></asp:Label>
        <asp:TextBox ID="CardNameTextBox" runat="server"></asp:TextBox>
    </div>

    <div>
        <asp:Label ID="CardPriceLabel" runat="server" Text="Card Price"></asp:Label>
        <asp:TextBox ID="CardPriceTextBox" runat="server"></asp:TextBox>
    </div>

    <div>
        <asp:Label ID="CardDescriptionLabel" runat="server" Text="Card Description"></asp:Label>
        <asp:TextBox ID="CardDescriptionTextBox" runat="server"></asp:TextBox>
    </div>

    <div>
        <asp:Label ID="TypeLabel" runat="server" Text="Type"></asp:Label>
        <asp:RadioButton ID="SpellRadioButton" Text="Spell" runat="server" GroupName="TypeRadioButton" Checked="true"/>
        <asp:RadioButton ID="MonsterRadioButton" Text="Monster" runat="server" GroupName="TypeRadioButton"/>
    </div>

    <div>
        <asp:Label ID="IsFoilLabel" runat="server" Text="Is Foil?"></asp:Label>
        <asp:RadioButton ID="YesRadioButton" Text="Yes" runat="server" GroupName="IsFoilRadioButton" Checked="true"/>
        <asp:RadioButton ID="NoRadioButton" Text="No" runat="server" GroupName="IsFoilRadioButton"/>
    </div>

    <asp:Label ID="ErrLabel" runat="server" Text="" ForeColor="Red"></asp:Label>
    <asp:Button ID="EditCardButton" runat="server" Text="Edit Card" OnClick="EditCardButton_Click"/>
</asp:Content>
