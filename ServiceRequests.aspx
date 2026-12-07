<%@ Page Title="Service Requests" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="ServiceRequests.aspx.cs" Inherits="SolarSync.AdminServiceRequests" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="page-title">Service Request Management</h1>
    <p>Review customer service requests and update their status. The database does not contain a response/reply field.</p>
    <asp:Label ID="MessageLabel" runat="server" CssClass="d-block mb-3" />
    <div class="card p-3 mb-4">
        <div class="row g-2 align-items-end">
            <div class="col-md-6">
                <label for="SearchTextBox" class="form-label">Search customer, project, service type or description</label>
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
        <asp:GridView ID="RequestsGrid" runat="server" AutoGenerateColumns="false" CssClass="table" EmptyDataText="No service requests are available." OnRowCommand="RequestsGrid_RowCommand">
            <Columns>
                <asp:BoundField DataField="CustomerName" HeaderText="Customer" />
                <asp:BoundField DataField="ProjectName" HeaderText="Project" />
                <asp:BoundField DataField="ServiceType" HeaderText="Service Type" />
                <asp:BoundField DataField="Status" HeaderText="Status" />
                <asp:BoundField DataField="CreatedDate" HeaderText="Submitted" DataFormatString="{0:dd MMM yyyy HH:mm}" />
                <asp:TemplateField HeaderText="Details">
                    <ItemTemplate>
                        <asp:LinkButton ID="ViewRequestButton" runat="server" Text="View details" CommandName="ViewRequest" CommandArgument='<%# Eval("ServiceRequestID") %>' CssClass="btn btn-sm btn-outline-primary" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
    <asp:Panel ID="RequestDetailsPanel" runat="server" Visible="false" CssClass="card p-3 mt-4">
        <h2 class="h4">Request Details</h2>
        <div class="row">
            <div class="col-md-6">
                <p><strong>Customer:</strong> <asp:Label ID="DetailCustomerLabel" runat="server" /></p>
                <p><strong>Email:</strong> <asp:Label ID="DetailEmailLabel" runat="server" /></p>
                <p><strong>Project:</strong> <asp:Label ID="DetailProjectLabel" runat="server" /></p>
                <p><strong>Location:</strong> <asp:Label ID="DetailLocationLabel" runat="server" /></p>
            </div>
            <div class="col-md-6">
                <p><strong>Service type:</strong> <asp:Label ID="DetailTypeLabel" runat="server" /></p>
                <p><strong>Submitted:</strong> <asp:Label ID="DetailDateLabel" runat="server" /></p>
                <p><strong>Description:</strong></p>
                <asp:Label ID="DetailDescriptionLabel" runat="server" />
            </div>
        </div>
        <div class="row g-2 align-items-end">
            <div class="col-md-4">
                <label for="StatusTextBox" class="form-label">New status (up to 50 characters)</label>
                <asp:TextBox ID="StatusTextBox" runat="server" CssClass="form-control" MaxLength="50" />
                <asp:RequiredFieldValidator ID="StatusRequired" runat="server" ControlToValidate="StatusTextBox" ErrorMessage="Status is required." ValidationGroup="RequestStatus" CssClass="text-danger" Display="Dynamic" />
            </div>
            <div class="col-md-3">
                <asp:Button ID="SaveStatusButton" runat="server" Text="Update Status" CssClass="btn btn-warning" ValidationGroup="RequestStatus" OnClick="SaveStatusButton_Click" OnClientClick="return confirm('Update this service request status?');" />
            </div>
        </div>
    </asp:Panel>
</asp:Content>
