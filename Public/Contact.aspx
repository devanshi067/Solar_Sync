<%@ Page Title="Contact" Language="C#" MasterPageFile="~/Public/Public.Master" AutoEventWireup="true" CodeBehind="Contact.aspx.cs" Inherits="SolarSync.Contact" %>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main>
        <section class="hero mb-5">
            <p class="text-amber fw-bold">LET'S CONNECT</p>
            <h1>Tell us about your energy goals.</h1>
            <p class="lead">Our team will review your enquiry and get back to you.</p>
        </section>
        <div class="row g-4">
            <div class="col-lg-7">
                <div class="card-solar">
                    <asp:ValidationSummary ID="ContactSummary" runat="server" CssClass="alert alert-danger" ValidationGroup="Contact" HeaderText="Please correct the highlighted fields." />
                    <div class="mb-3">
                        <label for="FullNameTextBox" class="form-label">Full name</label>
                        <asp:TextBox ID="FullNameTextBox" runat="server" CssClass="form-control" MaxLength="120"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="FullNameRequired" runat="server" ControlToValidate="FullNameTextBox" ErrorMessage="Full name is required." Text="Required" CssClass="validation-error" ValidationGroup="Contact" />
                    </div>
                    <div class="mb-3">
                        <label for="EmailTextBox" class="form-label">Email</label>
                        <asp:TextBox ID="EmailTextBox" runat="server" CssClass="form-control" TextMode="Email" MaxLength="150"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="EmailRequired" runat="server" ControlToValidate="EmailTextBox" ErrorMessage="Email is required." Text="Required" CssClass="validation-error" ValidationGroup="Contact" />
                        <asp:RegularExpressionValidator ID="EmailFormat" runat="server" ControlToValidate="EmailTextBox" ValidationExpression="^[^\s@]+@[^\s@]+\.[^\s@]+$" ErrorMessage="Enter a valid email address." Text="Invalid email" CssClass="validation-error" ValidationGroup="Contact" />
                    </div>
                    <div class="mb-3">
                        <label for="PhoneTextBox" class="form-label">Phone</label>
                        <asp:TextBox ID="PhoneTextBox" runat="server" CssClass="form-control" MaxLength="30"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="PhoneRequired" runat="server" ControlToValidate="PhoneTextBox" ErrorMessage="Phone is required." Text="Required" CssClass="validation-error" ValidationGroup="Contact" />
                        <asp:RegularExpressionValidator ID="PhoneFormat" runat="server" ControlToValidate="PhoneTextBox" ValidationExpression="^[0-9+()\-\s]{7,30}$" ErrorMessage="Enter a valid phone number." Text="Invalid phone" CssClass="validation-error" ValidationGroup="Contact" />
                    </div>
                    <div class="mb-4">
                        <label for="MessageTextBox" class="form-label">Message</label>
                        <asp:TextBox ID="MessageTextBox" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="5" MaxLength="2000"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="MessageRequired" runat="server" ControlToValidate="MessageTextBox" ErrorMessage="Message is required." Text="Required" CssClass="validation-error" ValidationGroup="Contact" />
                    </div>
                    <asp:Button ID="SubmitButton" runat="server" Text="Send enquiry" CssClass="btn btn-solar" OnClick="SubmitButton_Click" ValidationGroup="Contact" />
                    <asp:Label ID="StatusLabel" runat="server" EnableViewState="false" CssClass="d-block mt-3"></asp:Label>
                </div>
            </div>
            <div class="col-lg-5">
                <div class="card-solar">
                    <h2>Contact SolarSync</h2>
                    <p>We are here to help you understand your options and plan your next step.</p>
                    <p><strong>Email:</strong> hello@solarsync.example<br /><strong>Phone:</strong> +1 555 010 2024</p>
                </div>
            </div>
        </div>
    </main>
</asp:Content>
