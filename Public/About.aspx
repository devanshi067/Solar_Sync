<%@ Page Title="About" Language="C#" MasterPageFile="~/Public/Public.Master" AutoEventWireup="true" CodeBehind="About.aspx.cs" Inherits="SolarSync.About" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main>
        <section class="hero mb-5">
            <p class="text-amber fw-bold">ABOUT SOLARSYNC</p>
            <h1>Energy expertise with a human approach.</h1>
            <p class="lead">We help families and organizations make confident decisions about solar energy.</p>
        </section>
        <section class="row g-4 mb-5">
            <div class="col-md-6">
                <div class="card-solar">
                    <h2 class="section-title">Our mission</h2>
                    <p>Make clean energy accessible through practical advice, dependable installation, and support that
                        lasts beyond project handover.</p>
                </div>
            </div>
            <div class="col-md-6">
                <div class="card-solar">
                    <h2 class="section-title">Our vision</h2>
                    <p>A future where every community can benefit from affordable, resilient, and responsible energy.
                    </p>
                </div>
            </div>
        </section>
        <section class="card-solar mb-5">
            <h2 class="section-title">Why choose SolarSync?</h2>
            <div class="row g-4">
                <div class="col-md-4">
                    <h3>Clear guidance</h3>
                    <p>We explain your options in plain language.</p>
                </div>
                <div class="col-md-4">
                    <h3>Quality delivery</h3>
                    <p>We plan each installation around your property and goals.</p>
                </div>
                <div class="col-md-4">
                    <h3>Long-term support</h3>
                    <p>We remain available for maintenance and energy questions.</p>
                </div>
            </div>
        </section>
        <section>
            <h2 class="section-title">The value of solar energy</h2>
            <p class="section-lead">Solar panels turn sunlight into usable electricity, helping reduce reliance on
                traditional power sources. With the right system size and good maintenance, solar can be a meaningful
                long-term investment.</p>
        </section>
    </main>
</asp:Content>
