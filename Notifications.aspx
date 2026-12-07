<%@ Page Title="Notification Management" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Notifications.aspx.cs" Inherits="SolarSync.AdminNotifications" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="page-title">Customer Notifications</h1>
    <p>Create notifications using the existing message, read-state and date fields.</p>
    <asp:Label ID="MessageLabel" runat="server" CssClass="d-block mb-3" />
    <div class="card p-4 mb-4">
        <h2 class="h4">Send a notification</h2>
        <div class="mb-3">
            <label for="CustomerDropDown" class="form-label">Customer</label>
            <asp:DropDownList ID="CustomerDropDown" runat="server" CssClass="form-select" />
            <asp:RequiredFieldValidator ID="CustomerRequired" runat="server" ControlToValidate="CustomerDropDown" InitialValue="" ErrorMessage="Select a customer." ValidationGroup="Notification" CssClass="text-danger" Display="Dynamic" />
        </div>
        <div class="mb-3">
            <label for="NotificationMessageTextBox" class="form-label">Message</label>
            <asp:TextBox ID="NotificationMessageTextBox" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4" MaxLength="2000" />
            <asp:RequiredFieldValidator ID="NotificationMessageRequired" runat="server" ControlToValidate="NotificationMessageTextBox" ErrorMessage="Enter a notification message." ValidationGroup="Notification" CssClass="text-danger" Display="Dynamic" />
        </div>
        <asp:Button ID="SendButton" runat="server" Text="Create notification" CssClass="btn btn-warning" ValidationGroup="Notification" OnClick="SendButton_Click" />
        <asp:ValidationSummary runat="server" ValidationGroup="Notification" CssClass="text-danger mt-2" />
    </div>
    <div class="card p-3">
        <h2 class="h4">Recent notifications</h2>
        <asp:GridView ID="NotificationsGrid" runat="server" AutoGenerateColumns="false" CssClass="table" EmptyDataText="No notifications have been created.">
            <Columns>
                <asp:BoundField DataField="CustomerName" HeaderText="Customer" />
                <asp:BoundField DataField="Message" HeaderText="Message" />
                <asp:BoundField DataField="ReadStatus" HeaderText="Read status" />
                <asp:BoundField DataField="CreatedDate" HeaderText="Created" DataFormatString="{0:dd MMM yyyy HH:mm}" />
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
