namespace SolarSync
{
    public partial class SolarCalculator
    {
        protected global::System.Web.UI.WebControls.ValidationSummary CalculatorSummary;
        protected global::System.Web.UI.WebControls.TextBox BillTextBox;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator BillRequired;
        protected global::System.Web.UI.WebControls.RegularExpressionValidator BillFormat;
        protected global::System.Web.UI.WebControls.RangeValidator BillRange;
        protected global::System.Web.UI.WebControls.TextBox RateTextBox;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator RateRequired;
        protected global::System.Web.UI.WebControls.RegularExpressionValidator RateFormat;
        protected global::System.Web.UI.WebControls.RangeValidator RateRange;
        protected global::System.Web.UI.WebControls.Button CalculateButton;
        protected global::System.Web.UI.WebControls.Panel ResultPanel;
        protected global::System.Web.UI.WebControls.Label ConsumptionLabel;
        protected global::System.Web.UI.WebControls.Label SavingsLabel;
    }
}
