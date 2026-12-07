<%@ Page Title="Site Surveys" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="SiteSurveys.aspx.cs" Inherits="SolarSync.AdminSiteSurveys" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="page-title">Site Surveys</h1>
    <div class="alert alert-info" role="status">
        Site survey management is unavailable because the verified SolarSyncDB schema contains no site survey table or survey-specific project columns. No survey records or status controls are available.
    </div>
    <p>To enable this module, approve a database schema change defining survey records and their relationship to projects/customers.</p>
</asp:Content>
