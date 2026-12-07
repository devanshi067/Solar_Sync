<%@ Page Title="Maintenance Requests" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Maintenance.aspx.cs" Inherits="SolarSync.AdminMaintenance" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="page-title">Maintenance Requests</h1>
    <p>This view uses customer requests whose stored service type is “Maintenance”. The database does not have a separate maintenance-work-order or maintenance-history table.</p>
    <asp:Label ID="MessageLabel" runat="server" CssClass="d-block mb-3" />
    <div class="card p-3 mb-4">
        <div class="row g-2 align-items-end">
            <div class="col-md-6">
                <label for="SearchTextBox" class="form-label">Search customer, project or description</label>
                <asp:TextBox ID="SearchTextBox" runat="server" CssClass="form-control" MaxLength="2000" />
            </div>
            <div class="col-md-3">
                <label for="StatusFilterDropDown" class="form-label">Status</label>
                <asp:DropDownList ID="StatusFilterDropDown" runat="server" CssClass="form-select" />
            </div>
            <div class="col-md-3 d-flex gap-2">
                <asp:Button ID="SearchButton" runat="server" Text="Filter" CssClass="btn btn-warning" OnClick="SearchButton_Click" />
                <asp:Button ID="ClearButton" runat="server" Text="Clear" CssClass="btn btn-outline-secondary" CausesValidation="false" OnClick="ClearButton_Click" />
            </div>
        </div>
    </div>
    <div class="card p-3">
        <asp:GridView ID="MaintenanceGrid" runat="server" AutoGenerateColumns="false" CssClass="table" EmptyDataText="No maintenance-type service requests are currently recorded." OnRowCommand="MaintenanceGrid_RowCommand">
            <Columns>
                <asp:BoundField DataField="CustomerName" HeaderText="Customer" />
                <asp:BoundField DataField="ProjectName" HeaderText="Project" />
                <asp:BoundField DataField="IssueDescription" HeaderText="Request" />
                <asp:BoundField DataField="Status" HeaderText="Request Status" />
                <asp:BoundField DataField="CreatedDate" HeaderText="Submitted" DataFormatString="{0:dd MMM yyyy HH:mm}" />
                <asp:TemplateField HeaderText="Details">
                    <ItemTemplate>
                        <asp:LinkButton ID="ViewMaintenanceButton" runat="server" Text="View details" CommandName="ViewMaintenance" CommandArgument='<%# Eval("ServiceRequestID") %>' CssClass="btn btn-sm btn-outline-primary" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
    <asp:Panel ID="MaintenanceDetailsPanel" runat="server" Visible="false" CssClass="card p-3 mt-4">
        <h2 class="h4">Maintenance Request Details</h2>
        <p><strong>Customer:</strong> <asp:Label ID="DetailCustomerLabel" runat="server" /></p>
        <p><strong>Project:</strong> <asp:Label ID="DetailProjectLabel" runat="server" /></p>
        <p><strong>Location:</strong> <asp:Label ID="DetailLocationLabel" runat="server" /></p>
        <p><strong>Submitted:</strong> <asp:Label ID="DetailDateLabel" runat="server" /></p>
        <p><strong>Description:</strong><br /><asp:Label ID="DetailDescriptionLabel" runat="server" /></p>
        <div class="row g-2 align-items-end">
            <div class="col-md-4">
                <label for="StatusTextBox" class="form-label">Request status (up to 50 characters)</label>
                <asp:TextBox ID="StatusTextBox" runat="server" CssClass="form-control" MaxLength="50" />
                <asp:RequiredFieldValidator ID="StatusRequired" runat="server" ControlToValidate="StatusTextBox" ErrorMessage="Status is required." ValidationGroup="MaintenanceStatus" CssClass="text-danger" Display="Dynamic" />
            </div>
            <div class="col-md-3">
                <asp:Button ID="SaveStatusButton" runat="server" Text="Update Request Status" CssClass="btn btn-warning" ValidationGroup="MaintenanceStatus" OnClick="SaveStatusButton_Click" OnClientClick="return confirm('Update this maintenance request status?');" />
            </div>
        </div>
    </asp:Panel>
</asp:Content>
