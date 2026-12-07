namespace SolarSync
{
    public partial class AdminInvoices
    {
        protected global::System.Web.UI.WebControls.Label MessageLabel;
        protected global::System.Web.UI.WebControls.DropDownList CustomerDropDown;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator CustomerRequired;
        protected global::System.Web.UI.WebControls.DropDownList ProjectDropDown;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator ProjectRequired;
        protected global::System.Web.UI.WebControls.TextBox InvoiceNumberTextBox;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator InvoiceNumberRequired;
        protected global::System.Web.UI.WebControls.TextBox InvoiceDateTextBox;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator InvoiceDateRequired;
        protected global::System.Web.UI.WebControls.TextBox TotalAmountTextBox;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator TotalAmountRequired;
        protected global::System.Web.UI.WebControls.Button CreateInvoiceButton;
        protected global::System.Web.UI.WebControls.GridView InvoicesGrid;
    }
}
