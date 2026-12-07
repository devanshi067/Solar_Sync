<%@ Page Title="FAQ" Language="C#" MasterPageFile="~/Public/Public.Master" AutoEventWireup="true" CodeBehind="FAQ.aspx.cs" Inherits="SolarSync.FAQ" %>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main>
        <section class="hero mb-5">
            <p class="text-amber fw-bold">QUESTIONS, ANSWERED</p>
            <h1>Solar made clear.</h1>
            <p class="lead">Here are answers to common questions about solar energy and installation.</p>
        </section>
        <div class="row justify-content-center">
            <div class="col-lg-9">
                <div class="accordion" id="solarFaq">
                    <div class="accordion-item card-solar mb-3">
                        <h2 class="accordion-header" id="faqHeadingOne"><button class="accordion-button" type="button" data-bs-toggle="collapse" data-bs-target="#faqOne" aria-expanded="true" aria-controls="faqOne">How does a solar system work?</button></h2>
                        <div id="faqOne" class="accordion-collapse collapse show" aria-labelledby="faqHeadingOne" data-bs-parent="#solarFaq"><div class="accordion-body">Solar panels convert sunlight into electricity. An inverter makes that electricity usable by your home or business.</div></div>
                    </div>
                    <div class="accordion-item card-solar mb-3">
                        <h2 class="accordion-header" id="faqHeadingTwo"><button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#faqTwo" aria-expanded="false" aria-controls="faqTwo">How long does installation take?</button></h2>
                        <div id="faqTwo" class="accordion-collapse collapse" aria-labelledby="faqHeadingTwo" data-bs-parent="#solarFaq"><div class="accordion-body">The time depends on the property and system size. After the site inspection, we provide a clear project schedule.</div></div>
                    </div>
                    <div class="accordion-item card-solar mb-3">
                        <h2 class="accordion-header" id="faqHeadingThree"><button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#faqThree" aria-expanded="false" aria-controls="faqThree">Can solar reduce my electricity bill?</button></h2>
                        <div id="faqThree" class="accordion-collapse collapse" aria-labelledby="faqHeadingThree" data-bs-parent="#solarFaq"><div class="accordion-body">Solar can reduce the amount of electricity you buy from the grid. The exact result depends on your usage, system size, and local rates.</div></div>
                    </div>
                    <div class="accordion-item card-solar mb-3">
                        <h2 class="accordion-header" id="faqHeadingFour"><button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#faqFour" aria-expanded="false" aria-controls="faqFour">Does a solar system need maintenance?</button></h2>
                        <div id="faqFour" class="accordion-collapse collapse" aria-labelledby="faqHeadingFour" data-bs-parent="#solarFaq"><div class="accordion-body">Regular visual checks and occasional cleaning help your system perform well. SolarSync can also help with maintenance planning.</div></div>
                    </div>
                    <div class="accordion-item card-solar mb-3">
                        <h2 class="accordion-header" id="faqHeadingFive"><button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#faqFive" aria-expanded="false" aria-controls="faqFive">How do I get started?</button></h2>
                        <div id="faqFive" class="accordion-collapse collapse" aria-labelledby="faqHeadingFive" data-bs-parent="#solarFaq"><div class="accordion-body">Register an account, use our calculator for an initial estimate, or contact our team for a consultation.</div></div>
                    </div>
                </div>
            </div>
        </div>
    </main>
</asp:Content>
