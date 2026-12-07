<%@ Page Title="Invoice Management" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Invoices.aspx.cs" Inherits="SolarSync.AdminInvoices" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="page-title">Invoice Management</h1>
    <p>Create invoices from the existing customer, project, invoice number, date, total and payment-status fields. The database has no payment amount field or online payment processing.</p>
    <asp:Label ID="MessageLabel" runat="server" CssClass="d-block mb-3" />
    <div class="card p-4 mb-4">
        <h2 class="h4">Create invoice</h2>
        <div class="row g-3">
            <div class="col-md-6">
                <label for="CustomerDropDown" class="form-label">Customer</label>
                <asp:DropDownList ID="CustomerDropDown" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="CustomerDropDown_SelectedIndexChanged" />
                <asp:RequiredFieldValidator ID="CustomerRequired" runat="server" ControlToValidate="CustomerDropDown" InitialValue="" ErrorMessage="Select a customer." ValidationGroup="Invoice" CssClass="text-danger" Display="Dynamic" />
            </div>
            <div class="col-md-6">
                <label for="ProjectDropDown" class="form-label">Project</label>
                <asp:DropDownList ID="ProjectDropDown" runat="server" CssClass="form-select" />
                <asp:RequiredFieldValidator ID="ProjectRequired" runat="server" ControlToValidate="ProjectDropDown" InitialValue="" ErrorMessage="Select a project belonging to the selected customer." ValidationGroup="Invoice" CssClass="text-danger" Display="Dynamic" />
            </div>
            <div class="col-md-6">
                <label for="InvoiceNumberTextBox" class="form-label">Invoice number</label>
                <asp:TextBox ID="InvoiceNumberTextBox" runat="server" CssClass="form-control" MaxLength="100" />
                <asp:RequiredFieldValidator ID="InvoiceNumberRequired" runat="server" ControlToValidate="InvoiceNumberTextBox" ErrorMessage="Invoice number is required." ValidationGroup="Invoice" CssClass="text-danger" Display="Dynamic" />
            </div>
            <div class="col-md-6">
                <label for="InvoiceDateTextBox" class="form-label">Invoice date</label>
                <asp:TextBox ID="InvoiceDateTextBox" runat="server" CssClass="form-control" TextMode="Date" />
                <asp:RequiredFieldValidator ID="InvoiceDateRequired" runat="server" ControlToValidate="InvoiceDateTextBox" ErrorMessage="Invoice date is required." ValidationGroup="Invoice" CssClass="text-danger" Display="Dynamic" />
            </div>
            <div class="col-md-6">
                <label for="TotalAmountTextBox" class="form-label">Total amount</label>
                <asp:TextBox ID="TotalAmountTextBox" runat="server" CssClass="form-control" TextMode="Number" step="0.01" min="0.01" MaxLength="18" />
                <asp:RequiredFieldValidator ID="TotalAmountRequired" runat="server" ControlToValidate="TotalAmountTextBox" ErrorMessage="Invoice amount is required." ValidationGroup="Invoice" CssClass="text-danger" Display="Dynamic" />
            </div>
        </div>
        <asp:Button ID="CreateInvoiceButton" runat="server" Text="Create invoice" CssClass="btn btn-warning mt-3" ValidationGroup="Invoice" OnClick="CreateInvoiceButton_Click" />
        <asp:ValidationSummary runat="server" ValidationGroup="Invoice" CssClass="text-danger mt-2" />
    </div>
    <div class="card p-3">
        <h2 class="h4">Recent invoices</h2>
        <asp:GridView ID="InvoicesGrid" runat="server" AutoGenerateColumns="false" CssClass="table" EmptyDataText="No invoices have been created.">
            <Columns>
                <asp:BoundField DataField="InvoiceNumber" HeaderText="Invoice" />
                <asp:BoundField DataField="CustomerName" HeaderText="Customer" />
                <asp:BoundField DataField="ProjectName" HeaderText="Project" />
                <asp:BoundField DataField="InvoiceDate" HeaderText="Date" DataFormatString="{0:dd MMM yyyy}" />
                <asp:BoundField DataField="TotalAmount" HeaderText="Total" DataFormatString="{0:C2}" />
                <asp:BoundField DataField="PaymentStatus" HeaderText="Payment status" />
                <asp:BoundField DataField="PaymentDate" HeaderText="Latest payment" DataFormatString="{0:dd MMM yyyy}" />
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
