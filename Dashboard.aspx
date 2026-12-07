<%@ Page Title="Admin Dashboard" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="SolarSync.AdminDashboard" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="page-title">Admin Dashboard</h1>
    <p>Current SolarSync activity.</p>
    <div class="row g-3 mb-4">
        <div class="col-md-4"><a class="text-decoration-none text-reset" href="~/Admin/Customers.aspx" runat="server"><div class="summary-card"><div>Total Customers</div><div class="summary-value"><asp:Label ID="CustomersLabel" runat="server" /></div></div></a></div>
        <div class="col-md-4"><a class="text-decoration-none text-reset" href="~/Admin/Projects.aspx" runat="server"><div class="summary-card"><div>Total Projects</div><div class="summary-value"><asp:Label ID="ProjectsLabel" runat="server" /></div></div></a></div>
        <div class="col-md-4"><a class="text-decoration-none text-reset" href="~/Admin/Projects.aspx" runat="server"><div class="summary-card"><div>Pending Projects</div><div class="summary-value"><asp:Label ID="PendingProjectsLabel" runat="server" /></div></div></a></div>
        <div class="col-md-4"><a class="text-decoration-none text-reset" href="~/Admin/Projects.aspx" runat="server"><div class="summary-card"><div>Completed Projects</div><div class="summary-value"><asp:Label ID="CompletedProjectsLabel" runat="server" /></div></div></a></div>
        <div class="col-md-4"><a class="text-decoration-none text-reset" href="~/Admin/ServiceRequests.aspx" runat="server"><div class="summary-card"><div>Total Service Requests</div><div class="summary-value"><asp:Label ID="ServiceRequestsLabel" runat="server" /></div></div></a></div>
        <div class="col-md-4"><a class="text-decoration-none text-reset" href="~/Admin/ServiceRequests.aspx" runat="server"><div class="summary-card"><div>Pending Service Requests</div><div class="summary-value"><asp:Label ID="PendingServiceRequestsLabel" runat="server" /></div></div></a></div>
        <div class="col-md-4"><a class="text-decoration-none text-reset" href="~/Admin/Invoices.aspx" runat="server"><div class="summary-card"><div>Total Invoices</div><div class="summary-value"><asp:Label ID="InvoicesLabel" runat="server" /></div></div></a></div>
    </div>
    <div class="row g-4">
        <div class="col-lg-7">
            <div class="card p-3">
                <h2 class="h4">Recent Projects</h2>
                <asp:GridView ID="ProjectsGrid" runat="server" AutoGenerateColumns="false" CssClass="table" EmptyDataText="No projects found.">
                    <Columns>
                        <asp:BoundField DataField="ProjectName" HeaderText="Project" />
                        <asp:BoundField DataField="CustomerName" HeaderText="Customer" />
                        <asp:BoundField DataField="Location" HeaderText="Location" />
                        <asp:BoundField DataField="Status" HeaderText="Status" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
        <div class="col-lg-5">
            <div class="card p-3">
                <h2 class="h4">Recent Customer Activity</h2>
                <asp:GridView ID="CustomersGrid" runat="server" AutoGenerateColumns="false" CssClass="table" EmptyDataText="No customers found.">
                    <Columns>
                        <asp:BoundField DataField="FullName" HeaderText="Customer" />
                        <asp:BoundField DataField="Email" HeaderText="Email" />
                        <asp:BoundField DataField="CreatedDate" HeaderText="Registered" DataFormatString="{0:dd MMM yyyy}" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>
    <asp:Label ID="StatusLabel" runat="server" CssClass="d-block mt-3" />
</asp:Content>
