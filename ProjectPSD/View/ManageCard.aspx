<%@ Page Title="" Language="C#" MasterPageFile="~/View/Navbar.Master" AutoEventWireup="true" CodeBehind="ManageCard.aspx.cs" Inherits="ProjectPSD.View.ManageCard" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h1>Manage Card</h1>
    <asp:GridView ID="ManageCardGridView" runat="server" AutoGenerateColumns="false">
        <Columns>
            <asp:BoundField HeaderText="Card ID" DataField="CardID"/>
            <asp:BoundField HeaderText="Card Name" DataField="CardName"/>
            <asp:BoundField HeaderText="Card Price" DataField="CardPrice"/>

            <asp:TemplateField>
                <ItemTemplate>
                    <asp:Button ID="UpdateButton" runat="server" Text="Update" OnClick="UpdateButton_Click"/>                    
                </ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField>
                <ItemTemplate>
                    <asp:Button ID="DeleteButton" runat="server" Text="Delete" OnClick="DeleteButton_Click"/>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>

    <asp:Button ID="InsertCardButton" runat="server" Text="Insert New Card" OnClick="InsertCardButton_Click"/>
</asp:Content>
