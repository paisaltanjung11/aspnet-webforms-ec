<%@ Page Title="" Language="C#" MasterPageFile="~/View/Navbar.Master" AutoEventWireup="true" CodeBehind="CheckOut.aspx.cs" Inherits="ProjectPSD.View.CheckOut" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div>
        <asp:GridView ID="CheckOutGridView" runat="server" AutoGenerateColumns="false">
            <Columns>
                <asp:BoundField HeaderText="Cart ID" DataField="CartID"/>
                <asp:BoundField HeaderText="Card ID" DataField="CardID"/>
                <asp:BoundField HeaderText="Card Price" DataField="CardPrice"/>
                <asp:BoundField HeaderText="Quantity" DataField="Quantity"/>
                <asp:BoundField HeaderText="Total Price" DataField="TotalPrice"/>
            </Columns>
        </asp:GridView>
        <asp:Button ID="CheckOutButton" runat="server" Text="Check Out" OnClick="CheckOutButton_Click"/>
    </div>
</asp:Content>
