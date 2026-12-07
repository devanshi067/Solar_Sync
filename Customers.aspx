<%@ Page Title="Customer Management" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Customers.aspx.cs" Inherits="SolarSync.AdminCustomers" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="page-title">Customer Management</h1>
    <p>Browse registered customer accounts and their related projects.</p>
    <asp:Label ID="MessageLabel" runat="server" CssClass="d-block mb-3" />
    <div class="card p-3 mb-4">
        <div class="row g-2 align-items-end">
            <div class="col-md-8">
                <label for="SearchTextBox" class="form-label">Search name, email or phone</label>
                <asp:TextBox ID="SearchTextBox" runat="server" CssClass="form-control" MaxLength="150" />
            </div>
            <div class="col-md-4 d-flex gap-2">
                <asp:Button ID="SearchButton" runat="server" Text="Search" CssClass="btn btn-warning" OnClick="SearchButton_Click" />
                <asp:Button ID="ClearButton" runat="server" Text="Clear" CssClass="btn btn-outline-secondary" CausesValidation="false" OnClick="ClearButton_Click" />
            </div>
        </div>
    </div>
    <div class="card p-3">
        <asp:GridView ID="CustomersGrid" runat="server" AutoGenerateColumns="false" CssClass="table" EmptyDataText="No customers are available." OnRowCommand="CustomersGrid_RowCommand">
            <Columns>
                <asp:BoundField DataField="FullName" HeaderText="Customer" />
                <asp:BoundField DataField="Email" HeaderText="Email" />
                <asp:BoundField DataField="Phone" HeaderText="Phone" />
                <asp:BoundField DataField="CreatedDate" HeaderText="Registered" DataFormatString="{0:dd MMM yyyy}" />
                <asp:TemplateField HeaderText="Details">
                    <ItemTemplate>
                        <asp:LinkButton ID="ViewCustomerButton" runat="server" Text="View details" CommandName="ViewCustomer" CommandArgument='<%# Eval("CustomerID") %>' CssClass="btn btn-sm btn-outline-primary" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
    <asp:Panel ID="CustomerDetailsPanel" runat="server" Visible="false" CssClass="card p-3 mt-4">
        <h2 class="h4">Customer Details</h2>
        <div class="row">
            <div class="col-md-6"><p><strong>Name:</strong> <asp:Label ID="DetailNameLabel" runat="server" /></p><p><strong>Email:</strong> <asp:Label ID="DetailEmailLabel" runat="server" /></p></div>
            <div class="col-md-6"><p><strong>Phone:</strong> <asp:Label ID="DetailPhoneLabel" runat="server" /></p><p><strong>Address:</strong> <asp:Label ID="DetailAddressLabel" runat="server" /></p></div>
        </div>
        <h3 class="h5">Related Projects</h3>
        <asp:GridView ID="CustomerProjectsGrid" runat="server" AutoGenerateColumns="false" CssClass="table" EmptyDataText="This customer has no projects.">
            <Columns>
                <asp:BoundField DataField="ProjectName" HeaderText="Project" />
                <asp:BoundField DataField="Location" HeaderText="Location" />
                <asp:BoundField DataField="Status" HeaderText="Status" />
                <asp:BoundField DataField="CreatedDate" HeaderText="Registered" DataFormatString="{0:dd MMM yyyy}" />
            </Columns>
        </asp:GridView>
    </asp:Panel>
</asp:Content>
