<%@ Page Title="Admin Reports" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Reports.aspx.cs" Inherits="SolarSync.AdminReports" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="page-title">Reports</h1>
    <p>Current summaries and recent activity from the SolarSync database.</p>
    <asp:Label ID="MessageLabel" runat="server" CssClass="d-block mb-3" />

    <div class="row g-3 mb-4">
        <div class="col-md-4"><div class="summary-card"><div>Registered Customers</div><div class="summary-value"><asp:Label ID="CustomersTotalLabel" runat="server" /></div></div></div>
        <div class="col-md-4"><div class="summary-card"><div>Total Projects</div><div class="summary-value"><asp:Label ID="ProjectsTotalLabel" runat="server" /></div></div></div>
        <div class="col-md-4"><div class="summary-card"><div>Service Requests</div><div class="summary-value"><asp:Label ID="ServiceRequestsTotalLabel" runat="server" /></div></div></div>
        <div class="col-md-4"><div class="summary-card"><div>Total Invoices</div><div class="summary-value"><asp:Label ID="InvoicesTotalLabel" runat="server" /></div><div>Total invoiced: <asp:Label ID="InvoicedAmountLabel" runat="server" /></div></div></div>
        <div class="col-md-4"><div class="summary-card"><div>Payment Records</div><div class="summary-value"><asp:Label ID="PaymentsTotalLabel" runat="server" /></div><div>Latest payment: <asp:Label ID="LatestPaymentDateLabel" runat="server" /></div></div></div>
    </div>

    <div class="row g-4 mb-4">
        <div class="col-lg-6">
            <div class="card p-3">
                <h2 class="h4">Projects by Status</h2>
                <asp:GridView ID="ProjectStatusGrid" runat="server" AutoGenerateColumns="false" CssClass="table" EmptyDataText="No project status records are available.">
                    <Columns>
                        <asp:BoundField DataField="Status" HeaderText="Status" />
                        <asp:BoundField DataField="ProjectCount" HeaderText="Projects" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
        <div class="col-lg-6">
            <div class="card p-3">
                <h2 class="h4">Service Requests by Type and Status</h2>
                <asp:GridView ID="ServiceRequestSummaryGrid" runat="server" AutoGenerateColumns="false" CssClass="table" EmptyDataText="No service request records are available.">
                    <Columns>
                        <asp:BoundField DataField="ServiceType" HeaderText="Type" />
                        <asp:BoundField DataField="Status" HeaderText="Status" />
                        <asp:BoundField DataField="RequestCount" HeaderText="Requests" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>

    <div class="row g-4">
        <div class="col-lg-6">
            <div class="card p-3">
                <h2 class="h4">Recent Projects</h2>
                <asp:GridView ID="RecentProjectsGrid" runat="server" AutoGenerateColumns="false" CssClass="table" EmptyDataText="No project activity is available.">
                    <Columns>
                        <asp:BoundField DataField="ProjectName" HeaderText="Project" />
                        <asp:BoundField DataField="CustomerName" HeaderText="Customer" />
                        <asp:BoundField DataField="Status" HeaderText="Status" />
                        <asp:BoundField DataField="CreatedDate" HeaderText="Registered" DataFormatString="{0:dd MMM yyyy}" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
        <div class="col-lg-6">
            <div class="card p-3">
                <h2 class="h4">Recent Customer Registrations</h2>
                <asp:GridView ID="RecentCustomersGrid" runat="server" AutoGenerateColumns="false" CssClass="table" EmptyDataText="No customer activity is available.">
                    <Columns>
                        <asp:BoundField DataField="FullName" HeaderText="Customer" />
                        <asp:BoundField DataField="Email" HeaderText="Email" />
                        <asp:BoundField DataField="CreatedDate" HeaderText="Registered" DataFormatString="{0:dd MMM yyyy}" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>
