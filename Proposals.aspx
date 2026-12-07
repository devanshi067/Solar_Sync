<%@ Page Title="Proposal Management" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Proposals.aspx.cs" Inherits="SolarSync.AdminProposals" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="page-title">Proposal Management</h1>
    <div class="alert alert-info" role="status">
        Proposal management is unavailable because the verified SolarSyncDB schema contains no proposal table, proposal-status columns, or proposal document storage. No proposal records or actions are available.
    </div>
    <p>To enable this module, approve a schema change defining proposal records, project relationships, status fields and any document-storage requirements.</p>
</asp:Content>
