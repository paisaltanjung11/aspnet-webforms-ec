<%@ Page Title="" Language="C#" MasterPageFile="~/View/Navbar.Master" AutoEventWireup="true" CodeBehind="TransactionDetail.aspx.cs" Inherits="ProjectPSD.View.TransactionDetail" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h1>Transaction Detail</h1>
    <asp:Button ID="BackButton" runat="server" Text="Back" OnClick="BackButton_Click"/>
    <asp:Table ID="TransactionDetailTable" runat="server">
        <asp:TableRow>
            <asp:TableCell><strong>Transaction ID:</strong></asp:TableCell>
            <asp:TableCell id="TransactionIDCell"></asp:TableCell>
        </asp:TableRow>

        <asp:TableRow>
            <asp:TableCell><strong>Card ID:</strong></asp:TableCell>
            <asp:TableCell id="CardIDCell"></asp:TableCell>
        </asp:TableRow>

        <asp:TableRow>
            <asp:TableCell><strong>Quantity:</strong></asp:TableCell>
            <asp:TableCell id="QuantityCell"></asp:TableCell>
        </asp:TableRow>
    </asp:Table>
</asp:Content>
