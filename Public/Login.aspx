<%@ Page Title="Login" Language="C#" MasterPageFile="~/Public/Public.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="SolarSync.Login" %>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main>
        <section class="hero mb-5">
            <p class="text-amber fw-bold">WELCOME BACK</p>
            <h1>Log in to SolarSync.</h1>
            <p class="lead">Continue managing your solar journey.</p>
        </section>
        <div class="row justify-content-center">
            <div class="col-lg-6">
                <div class="card-solar">
                    <asp:ValidationSummary ID="LoginSummary" runat="server" CssClass="alert alert-danger" ValidationGroup="Login" HeaderText="Please correct the highlighted fields." />
                    <div class="mb-3">
                        <label for="AccountTypeDropDown" class="form-label">Account type</label>
                        <asp:DropDownList ID="AccountTypeDropDown" runat="server" CssClass="form-select">
                            <asp:ListItem Text="-- Select account type --" Value="" Selected="True" />
                            <asp:ListItem Text="Customer" Value="Customer" />
                            <asp:ListItem Text="Admin" Value="Admin" />
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="AccountTypeRequired" runat="server" ControlToValidate="AccountTypeDropDown" InitialValue="" ErrorMessage="Select Customer or Admin." Text="Required" CssClass="validation-error" ValidationGroup="Login" />
                    </div>
                    <div class="mb-3">
                        <label for="EmailTextBox" class="form-label">Email</label>
                        <asp:TextBox ID="EmailTextBox" runat="server" CssClass="form-control" TextMode="Email"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="EmailRequired" runat="server" ControlToValidate="EmailTextBox" ErrorMessage="Email is required." Text="Required" CssClass="validation-error" ValidationGroup="Login" />
                        <asp:RegularExpressionValidator ID="EmailFormat" runat="server" ControlToValidate="EmailTextBox" ValidationExpression="^[^\s@]+@[^\s@]+\.[^\s@]+$" ErrorMessage="Enter a valid email address." Text="Invalid email" CssClass="validation-error" ValidationGroup="Login" />
                    </div>
                    <div class="mb-4">
                        <label for="PasswordTextBox" class="form-label">Password</label>
                        <asp:TextBox ID="PasswordTextBox" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="PasswordRequired" runat="server" ControlToValidate="PasswordTextBox" ErrorMessage="Password is required." Text="Required" CssClass="validation-error" ValidationGroup="Login" />
                    </div>
                    <asp:Button ID="LoginButton" runat="server" Text="Log in" CssClass="btn btn-solar" OnClick="LoginButton_Click" ValidationGroup="Login" />
                    <asp:Label ID="StatusLabel" runat="server" EnableViewState="false" CssClass="d-block mt-3"></asp:Label>
                    <p class="mt-3 mb-0">New to SolarSync? <a runat="server" href="~/Public/Register.aspx">Create an account</a>.</p>
                </div>
            </div>
        </div>
    </main>
</asp:Content>
