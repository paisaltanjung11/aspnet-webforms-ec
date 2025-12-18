<%@ Page Title="" Language="C#" MasterPageFile="~/View/Navbar.Master" AutoEventWireup="true" CodeBehind="OrderCard.aspx.cs" Inherits="ProjectPSD.View.OrderCard" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h1>Order Card</h1>
    <asp:GridView ID="OrderCardGridView" runat="server" AutoGenerateColumns="false">
        <Columns>
            <asp:BoundField HeaderText="Card ID" DataField="CardID"/>
            <asp:BoundField HeaderText="Card Name" DataField="CardName"/>
            <asp:BoundField HeaderText="Card Price" DataField="CardPrice"/>

            <asp:TemplateField>
                <ItemTemplate>
                    <asp:Button ID="DetailButton" runat="server" Text="Detail" OnClick="DetailButton_Click"/>                    
                </ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField>
                <ItemTemplate>
                    <asp:Button ID="AddToCartButton" runat="server" Text="Add To Cart" OnClick="AddToCartButton_Click"/>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</asp:Content>
