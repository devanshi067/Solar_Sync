<%@ Page Title="Warranty" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Warranty.aspx.cs" Inherits="SolarSync.AdminWarranty" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="page-title">Warranty Management</h1>
    <div class="alert alert-info" role="status">
        Warranty information is unavailable because the verified SolarSyncDB schema has no warranty table or warranty-specific project columns. No warranty records, coverage dates, terms or status can be displayed.
    </div>
    <p>To enable warranty management, an approved schema change must define warranty records, project relationships, coverage details and relevant dates.</p>
</asp:Content>
