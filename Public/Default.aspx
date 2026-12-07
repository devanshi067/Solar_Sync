<%@ Page Title="Home" Language="C#" MasterPageFile="~/Public/Public.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="SolarSync._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main>
        <section class="hero mb-5">
            <div class="row align-items-center">
                <div class="col-lg-7">
                    <p class="text-amber fw-bold">CLEAN ENERGY, MADE SIMPLE</p>
                    <h1>Power your future with solar.</h1>
                    <p class="lead">SolarSync connects you with practical solar installation and energy management for a brighter, more sustainable tomorrow.</p>
                    <a class="btn btn-solar me-2" runat="server" href="~/Public/Register.aspx">Get started</a>
                    <a class="btn btn-outline-solar" runat="server" href="~/Public/Contact.aspx">Talk to our team</a>
                </div>
                <div class="col-lg-5 mt-4 mt-lg-0">
                    <div class="card-solar text-center">
                        <div class="display-1 text-amber">&#9728;</div>
                        <h3>Smarter energy starts here</h3>
                        <p class="mb-0">Plan, install, and manage your solar journey with one trusted partner.</p>
                    </div>
                </div>
            </div>
        </section>
        <section class="mb-5">
            <h2 class="section-title">Solar made personal</h2>
            <p class="section-lead">From your first consultation to project handover, SolarSync keeps every step clear, efficient, and focused on your energy goals.</p>
            <div class="row g-4 mt-2">
                <div class="col-md-4">
                    <div class="card-solar">
                        <div class="icon-box">&#8962;</div>
                        <h3>For your home</h3>
                        <p>Comfortable, reliable clean energy designed around your household.</p>
                    </div>
                </div>
                <div class="col-md-4">
                    <div class="card-solar">
                        <div class="icon-box">&#9635;</div>
                        <h3>For your business</h3>
                        <p>Reduce operating costs with solar systems built for commercial needs.</p>
                    </div>
                </div>
                <div class="col-md-4">
                    <div class="card-solar">
                        <div class="icon-box">&#10003;</div>
                        <h3>With confidence</h3>
                        <p>Clear advice, quality installation, and support after your system is live.</p>
                    </div>
                </div>
            </div>
        </section>
        <section class="row align-items-center mb-5">
            <div class="col-md-6">
                <h2 class="section-title">A better energy choice</h2>
                <p>Solar energy can lower electricity costs, reduce emissions, and provide more control over your energy future. Our team makes the process simple with honest guidance and dependable service.</p>
                <a href="~/Public/About.aspx" runat="server" class="btn btn-outline-solar">Learn about SolarSync</a>
            </div>
            <div class="col-md-6 mt-4 mt-md-0">
                <div class="card-solar">
                    <h3>Ready to explore solar?</h3>
                    <p>Use our quick calculator for an initial estimate, then contact us for a tailored conversation.</p>
                    <a href="~/Public/SolarCalculator.aspx" runat="server" class="btn btn-solar">Try the calculator</a>
                    <asp:LinkButton ID="DownloadButton" runat="server" CssClass="btn btn-link text-dark ms-2" OnClick="DownloadButton_Click">Download brochure</asp:LinkButton>
                    <asp:Label ID="BrochureStatusLabel" runat="server" EnableViewState="false" CssClass="d-block mt-2 text-danger" />
                </div>
            </div>
        </section>
    </main>
</asp:Content>
