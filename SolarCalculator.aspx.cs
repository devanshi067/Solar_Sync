using System;
using System.Globalization;
using System.Web.UI;

namespace SolarSync
{
    public partial class SolarCalculator : Page
    {
        protected void CalculateButton_Click(object sender, EventArgs e)
        {
            ResultPanel.Visible = false;
            Page.Validate("Calculator");
            if (!Page.IsValid)
            {
                return;
            }

            decimal bill = decimal.Parse(BillTextBox.Text, CultureInfo.CurrentCulture);
            decimal rate = decimal.Parse(RateTextBox.Text, CultureInfo.CurrentCulture);
            decimal monthlyUnits = bill / rate;
            decimal estimatedSavings = bill * 0.80m;

            ConsumptionLabel.Text = string.Format(CultureInfo.CurrentCulture, "Estimated monthly consumption: {0:N0} units.", monthlyUnits);
            SavingsLabel.Text = string.Format(CultureInfo.CurrentCulture, "Estimated monthly solar savings: {0:C}.", estimatedSavings);
            ResultPanel.Visible = true;
        }
    }
}
