<%@ Page Title="" Language="C#" MasterPageFile="~/View/Navbar.Master" AutoEventWireup="true" CodeBehind="CardDetail.aspx.cs" Inherits="ProjectPSD.View.CardDetail" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h1>Card Detail</h1>
    <asp:Button ID="BackButton" runat="server" Text="Back" OnClick="BackButton_Click"/>
    <asp:Table ID="DetailCardTable" runat="server">
        <asp:TableRow>
            <asp:TableCell><strong>Card ID:</strong></asp:TableCell>
            <asp:TableCell id="CardIDCell"></asp:TableCell>
        </asp:TableRow>

        <asp:TableRow>
            <asp:TableCell><strong>Card Name:</strong></asp:TableCell>
            <asp:TableCell id="CardNameCell"></asp:TableCell>
        </asp:TableRow>

        <asp:TableRow>
            <asp:TableCell><strong>Card Price:</strong></asp:TableCell>
            <asp:TableCell id="CardPriceCell"></asp:TableCell>
        </asp:TableRow>

        <asp:TableRow>
            <asp:TableCell><strong>Card Type:</strong></asp:TableCell>
            <asp:TableCell id="CardTypeCell"></asp:TableCell>
        </asp:TableRow>

        <asp:TableRow>
            <asp:TableCell><strong>Card Description:</strong></asp:TableCell>
            <asp:TableCell id="CardDescriptionCell"></asp:TableCell>
        </asp:TableRow>
    </asp:Table>
</asp:Content>
