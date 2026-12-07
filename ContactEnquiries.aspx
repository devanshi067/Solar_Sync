<%@ Page Title="Contact Enquiries" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="ContactEnquiries.aspx.cs" Inherits="SolarSync.AdminContactEnquiries" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="page-title">Contact Enquiries</h1>
    <p>Enquiries submitted through the Public Contact page. The database stores submissions but has no status or email-delivery field.</p>
    <asp:Label ID="MessageLabel" runat="server" CssClass="d-block mb-3" />
    <div class="card p-3 mb-4">
        <div class="row g-2 align-items-end">
            <div class="col-md-8">
                <label for="SearchTextBox" class="form-label">Search name, email, phone or message</label>
                <asp:TextBox ID="SearchTextBox" runat="server" CssClass="form-control" MaxLength="300" />
            </div>
            <div class="col-md-4 d-flex gap-2">
                <asp:Button ID="SearchButton" runat="server" Text="Search" CssClass="btn btn-warning" OnClick="SearchButton_Click" />
                <asp:Button ID="ClearButton" runat="server" Text="Clear" CssClass="btn btn-outline-secondary" CausesValidation="false" OnClick="ClearButton_Click" />
            </div>
        </div>
    </div>
    <div class="card p-3">
        <asp:GridView ID="EnquiriesGrid" runat="server" AutoGenerateColumns="false" CssClass="table" EmptyDataText="No contact enquiries have been submitted.">
            <Columns>
                <asp:BoundField DataField="FullName" HeaderText="Name" />
                <asp:BoundField DataField="Email" HeaderText="Email" />
                <asp:BoundField DataField="Phone" HeaderText="Phone" />
                <asp:BoundField DataField="Message" HeaderText="Message" />
                <asp:BoundField DataField="CreatedDate" HeaderText="Submitted" DataFormatString="{0:dd MMM yyyy HH:mm}" />
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
