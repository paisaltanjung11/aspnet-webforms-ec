<%@ Page Title="" Language="C#" MasterPageFile="~/View/Navbar.Master" AutoEventWireup="true" CodeBehind="TransactionHistory.aspx.cs" Inherits="ProjectPSD.View.TransactionHistory" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h1>Transaction History</h1>
    <div>
        <asp:GridView ID="TransactionHistoryGridView" runat="server" AutoGenerateColumns="false">
            <Columns>
                <asp:BoundField HeaderText="Transaction ID" DataField="TransactionID"/>
                <asp:BoundField HeaderText="Transaction Date" DataField="TransactionDate"/>
                <asp:BoundField HeaderText="CustomerID" DataField="CustomerID"/>
                <asp:BoundField HeaderText="Status" DataField="Status"/>

                <asp:TemplateField>
                    <ItemTemplate>
                        <asp:Button ID="TransactionDetailButton" runat="server" Text="Detail" OnClick="TransactionDetailButton_Click"/>      
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
