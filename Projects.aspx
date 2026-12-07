<%@ Page Title="Project Management" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Projects.aspx.cs" Inherits="SolarSync.AdminProjects" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="page-title">Project Management</h1>
    <p>Search projects and review project status, customer and installation information.</p>
    <asp:Label ID="MessageLabel" runat="server" CssClass="d-block mb-3" />
    <asp:Panel ID="AddProjectPanel" runat="server" CssClass="card p-3 mb-4">
        <h2 class="h4">Add Project</h2>
        <asp:ValidationSummary ID="AddProjectSummary" runat="server" ValidationGroup="AddProject" CssClass="alert alert-danger" HeaderText="Please correct the project details." />
        <div class="row g-3">
            <div class="col-md-6">
                <label for="CustomerDropDown" class="form-label">Customer</label>
                <asp:DropDownList ID="CustomerDropDown" runat="server" CssClass="form-select" />
                <asp:RequiredFieldValidator ID="CustomerRequired" runat="server" ControlToValidate="CustomerDropDown" InitialValue="" ErrorMessage="Select a customer." ValidationGroup="AddProject" CssClass="text-danger" Display="Dynamic" />
            </div>
            <div class="col-md-6">
                <label for="ProjectNameTextBox" class="form-label">Project name</label>
                <asp:TextBox ID="ProjectNameTextBox" runat="server" CssClass="form-control" MaxLength="150" />
                <asp:RequiredFieldValidator ID="ProjectNameRequired" runat="server" ControlToValidate="ProjectNameTextBox" ErrorMessage="Project name is required." ValidationGroup="AddProject" CssClass="text-danger" Display="Dynamic" />
            </div>
            <div class="col-md-6">
                <label for="LocationTextBox" class="form-label">Location (optional)</label>
                <asp:TextBox ID="LocationTextBox" runat="server" CssClass="form-control" MaxLength="300" />
            </div>
            <div class="col-md-3">
                <label for="SystemCapacityTextBox" class="form-label">System capacity in kW (optional)</label>
                <asp:TextBox ID="SystemCapacityTextBox" runat="server" CssClass="form-control" TextMode="Number" step="0.01" min="0.01" />
                <asp:RegularExpressionValidator ID="SystemCapacityFormat" runat="server" ControlToValidate="SystemCapacityTextBox" ValidationExpression="^\d{1,8}(\.\d{1,2})?$" ErrorMessage="Enter a capacity up to 99,999,999.99 kW." ValidationGroup="AddProject" CssClass="text-danger" Display="Dynamic" />
            </div>
            <div class="col-md-3">
                <label for="InstallationDateTextBox" class="form-label">Installation date (optional)</label>
                <asp:TextBox ID="InstallationDateTextBox" runat="server" CssClass="form-control" TextMode="Date" />
            </div>
        </div>
        <asp:Button ID="AddProjectButton" runat="server" Text="Add Project" CssClass="btn btn-warning mt-3 align-self-start" ValidationGroup="AddProject" OnClick="AddProjectButton_Click" />
    </asp:Panel>
    <div class="card p-3 mb-4">
        <div class="row g-2 align-items-end">
            <div class="col-md-6">
                <label for="SearchTextBox" class="form-label">Search project, location or customer</label>
                <asp:TextBox ID="SearchTextBox" runat="server" CssClass="form-control" MaxLength="300" />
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
        <asp:GridView ID="ProjectsGrid" runat="server" AutoGenerateColumns="false" CssClass="table" EmptyDataText="No projects match the selected filters." OnRowCommand="ProjectsGrid_RowCommand">
            <Columns>
                <asp:BoundField DataField="ProjectName" HeaderText="Project" />
                <asp:BoundField DataField="CustomerName" HeaderText="Customer" />
                <asp:BoundField DataField="Location" HeaderText="Location" />
                <asp:BoundField DataField="CreatedDate" HeaderText="Registered" DataFormatString="{0:dd MMM yyyy}" />
                <asp:BoundField DataField="Status" HeaderText="Status" />
                <asp:TemplateField HeaderText="Details">
                    <ItemTemplate>
                        <asp:LinkButton ID="ViewProjectButton" runat="server" Text="View details" CommandName="ViewProject" CommandArgument='<%# Eval("ProjectID") %>' CssClass="btn btn-sm btn-outline-primary" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
    <asp:Panel ID="ProjectDetailsPanel" runat="server" Visible="false" CssClass="card p-3 mt-4">
        <h2 class="h4">Project Details</h2>
        <div class="row">
            <div class="col-md-6">
                <p><strong>Project:</strong> <asp:Label ID="DetailProjectNameLabel" runat="server" /></p>
                <p><strong>Customer:</strong> <asp:Label ID="DetailCustomerLabel" runat="server" /></p>
                <p><strong>Location:</strong> <asp:Label ID="DetailLocationLabel" runat="server" /></p>
                <p><strong>Capacity:</strong> <asp:Label ID="DetailCapacityLabel" runat="server" /></p>
            </div>
            <div class="col-md-6">
                <p><strong>Registered:</strong> <asp:Label ID="DetailCreatedLabel" runat="server" /></p>
                <p><strong>Installation date:</strong> <asp:Label ID="DetailInstallationDateLabel" runat="server" /></p>
                <p><strong>Technician:</strong> <asp:Label ID="DetailTechnicianLabel" runat="server" /></p>
                <p><strong>Installation details:</strong> <asp:Label ID="DetailInstallationLabel" runat="server" /></p>
                <p><strong>Progress notes:</strong> <asp:Label ID="DetailProgressLabel" runat="server" /></p>
            </div>
        </div>
        <div class="row g-2 align-items-end">
            <div class="col-md-4">
                <label for="StatusTextBox" class="form-label">Project status (up to 50 characters)</label>
                <asp:TextBox ID="StatusTextBox" runat="server" CssClass="form-control" MaxLength="50" />
                <asp:RequiredFieldValidator ID="StatusRequired" runat="server" ControlToValidate="StatusTextBox" ErrorMessage="Status is required." ValidationGroup="ProjectStatus" CssClass="text-danger" Display="Dynamic" />
            </div>
            <div class="col-md-3">
                <asp:Button ID="SaveStatusButton" runat="server" Text="Update Status" CssClass="btn btn-warning" ValidationGroup="ProjectStatus" OnClick="SaveStatusButton_Click" OnClientClick="return confirm('Update this project status?');" />
            </div>
        </div>
    </asp:Panel>
</asp:Content>
