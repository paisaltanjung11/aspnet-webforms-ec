<%@ Page Title="" Language="C#" MasterPageFile="~/View/Navbar.Master" AutoEventWireup="true" CodeBehind="Cart.aspx.cs" Inherits="ProjectPSD.View.Cart" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div>
        <asp:GridView ID="CartGridView" runat="server" AutoGenerateColumns="false">
            <Columns>
                <asp:BoundField HeaderText="Cart ID" DataField="CartID"/>
                <asp:BoundField HeaderText="Card ID" DataField="CardID"/>
                <asp:BoundField HeaderText="Quantity" DataField="Quantity"/>

                <asp:TemplateField>
                    <ItemTemplate>
                        <asp:Button ID="DecreaseButton" runat="server" Text="<" OnClick="DecreaseButton_Click"/>      
                        <asp:Button ID="IncreaseButton" runat="server" Text=">" OnClick="IncreaseButton_Click"/>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
    <div>
        <asp:Button ID="ClearCartButton" runat="server" Text="Clear Cart" OnClick="ClearCartButton_Click"/>
        <asp:Button ID="CheckOutButton" runat="server" Text="Check Out" OnClick="CheckOutButton_Click"/>
    </div>
</asp:Content>
