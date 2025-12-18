<%@ Page Title="" Language="C#" MasterPageFile="~/View/Navbar.Master" AutoEventWireup="true" CodeBehind="HandleTransaction.aspx.cs" Inherits="ProjectPSD.View.HandleTransaction" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h1>Handle Transaction</h1>
    <div>
        <asp:GridView ID="HandleTransactionGridView" runat="server" AutoGenerateColumns="false">
            <Columns>
                <asp:BoundField HeaderText="Transaction ID" DataField="TransactionID"/>
                <asp:BoundField HeaderText="Transaction Date" DataField="TransactionDate"/>
                <asp:BoundField HeaderText="Status" DataField="Status"/>

                <asp:TemplateField>
                    <ItemTemplate>
                        <asp:Button ID="HandleTransactionButton" runat="server" Text="Handle Transaction" OnClick="HandleTransactionButton_Click"/>      
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
