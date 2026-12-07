<%@ Page Title="Installation Tracking" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Installations.aspx.cs" Inherits="SolarSync.AdminInstallations" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="page-title">Installation Tracking</h1>
    <p>Installation details are available from the existing project records. This view does not imply a separate installation workflow.</p>
    <asp:Label ID="MessageLabel" runat="server" CssClass="d-block mb-3" />
    <div class="card p-3">
        <asp:GridView ID="InstallationsGrid" runat="server" AutoGenerateColumns="false" CssClass="table" EmptyDataText="No project installation information is available.">
            <Columns>
                <asp:BoundField DataField="ProjectName" HeaderText="Project" />
                <asp:BoundField DataField="CustomerName" HeaderText="Customer" />
                <asp:BoundField DataField="Location" HeaderText="Location" />
                <asp:BoundField DataField="Status" HeaderText="Project Status" />
                <asp:BoundField DataField="InstallationDate" HeaderText="Installation Date" DataFormatString="{0:dd MMM yyyy}" />
                <asp:BoundField DataField="AssignedTechnician" HeaderText="Technician" />
                <asp:BoundField DataField="InstallationDetails" HeaderText="Installation Details" />
                <asp:BoundField DataField="ProgressNotes" HeaderText="Progress Notes" />
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
