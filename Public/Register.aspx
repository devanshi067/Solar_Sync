<%@ Page Title="Register" Language="C#" MasterPageFile="~/Public/Public.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="SolarSync.Register" %>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main>
        <section class="hero mb-5">
            <p class="text-amber fw-bold">JOIN SOLARSYNC</p>
            <h1>Create your account.</h1>
            <p class="lead">Register to start planning your solar journey.</p>
        </section>
        <div class="row justify-content-center">
            <div class="col-lg-7">
                <div class="card-solar">
                    <asp:ValidationSummary ID="RegisterSummary" runat="server" CssClass="alert alert-danger" ValidationGroup="Register" HeaderText="Please correct the highlighted fields." />
                    <div class="mb-3">
                        <label for="AccountTypeDropDown" class="form-label">Account type</label>
                        <asp:DropDownList ID="AccountTypeDropDown" runat="server" CssClass="form-select">
                            <asp:ListItem Text="-- Select account type --" Value="" Selected="True" />
                            <asp:ListItem Text="Customer" Value="Customer" />
                            <asp:ListItem Text="Admin" Value="Admin" />
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="AccountTypeRequired" runat="server" ControlToValidate="AccountTypeDropDown" InitialValue="" ErrorMessage="Select Customer or Admin." Text="Required" CssClass="validation-error" ValidationGroup="Register" />
                    </div>
                    <div class="mb-3">
                        <label for="FullNameTextBox" class="form-label">Full name</label>
                        <asp:TextBox ID="FullNameTextBox" runat="server" CssClass="form-control" MaxLength="120"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="FullNameRequired" runat="server" ControlToValidate="FullNameTextBox" ErrorMessage="Name is required." Text="Required" CssClass="validation-error" ValidationGroup="Register" />
                    </div>
                    <div class="mb-3">
                        <label for="EmailTextBox" class="form-label">Email</label>
                        <asp:TextBox ID="EmailTextBox" runat="server" CssClass="form-control" TextMode="Email" MaxLength="150"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="EmailRequired" runat="server" ControlToValidate="EmailTextBox" ErrorMessage="Email is required." Text="Required" CssClass="validation-error" ValidationGroup="Register" />
                        <asp:RegularExpressionValidator ID="EmailFormat" runat="server" ControlToValidate="EmailTextBox" ValidationExpression="^[^\s@]+@[^\s@]+\.[^\s@]+$" ErrorMessage="Enter a valid email address." Text="Invalid email" CssClass="validation-error" ValidationGroup="Register" />
                    </div>
                    <div class="mb-3">
                        <label for="PhoneTextBox" class="form-label">Phone</label>
                        <asp:TextBox ID="PhoneTextBox" runat="server" CssClass="form-control" MaxLength="30"></asp:TextBox>
                        <asp:RegularExpressionValidator ID="PhoneFormat" runat="server" ControlToValidate="PhoneTextBox" ValidationExpression="^[0-9+()\-\s]{7,30}$" ErrorMessage="Enter a valid phone number." Text="Invalid phone" CssClass="validation-error" ValidationGroup="Register" />
                    </div>
                    <div class="mb-3">
                        <label for="AddressTextBox" class="form-label">Address</label>
                        <asp:TextBox ID="AddressTextBox" runat="server" CssClass="form-control" MaxLength="300"></asp:TextBox>
                    </div>
                    <div class="mb-3">
                        <label for="PasswordTextBox" class="form-label">Password</label>
                        <asp:TextBox ID="PasswordTextBox" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="PasswordRequired" runat="server" ControlToValidate="PasswordTextBox" ErrorMessage="Password is required." Text="Required" CssClass="validation-error" ValidationGroup="Register" />
                        <asp:CustomValidator ID="PasswordStrength" runat="server" ControlToValidate="PasswordTextBox" OnServerValidate="PasswordStrength_ServerValidate" ErrorMessage="Password must be at least 8 characters." Text="Use at least 8 characters" CssClass="validation-error" ValidationGroup="Register" />
                    </div>
                    <div class="mb-4">
                        <label for="ConfirmPasswordTextBox" class="form-label">Confirm password</label>
                        <asp:TextBox ID="ConfirmPasswordTextBox" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="ConfirmRequired" runat="server" ControlToValidate="ConfirmPasswordTextBox" ErrorMessage="Please confirm your password." Text="Required" CssClass="validation-error" ValidationGroup="Register" />
                        <asp:CompareValidator ID="PasswordCompare" runat="server" ControlToValidate="ConfirmPasswordTextBox" ControlToCompare="PasswordTextBox" ErrorMessage="Passwords must match." Text="Passwords do not match" CssClass="validation-error" ValidationGroup="Register" />
                    </div>
                    <asp:Button ID="RegisterButton" runat="server" Text="Create account" CssClass="btn btn-solar" OnClick="RegisterButton_Click" ValidationGroup="Register" />
                    <asp:Label ID="StatusLabel" runat="server" EnableViewState="false" CssClass="d-block mt-3"></asp:Label>
                    <p class="mt-3 mb-0">Already registered? <a runat="server" href="~/Public/Login.aspx">Log in</a>.</p>
                </div>
            </div>
        </div>
    </main>
</asp:Content>
