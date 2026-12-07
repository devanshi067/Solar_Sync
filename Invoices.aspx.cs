using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using SolarSync.Common;

namespace SolarSync
{
    public partial class AdminInvoices : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindCustomers();
                BindProjects();
                InvoiceDateTextBox.Text = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                BindInvoices();
            }
        }

        protected void CustomerDropDown_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindProjects();
        }

        protected void CreateInvoiceButton_Click(object sender, EventArgs e)
        {
            Page.Validate("Invoice");
            int customerId;
            int projectId;
            decimal totalAmount;
            DateTime invoiceDate;
            string invoiceNumber = InvoiceNumberTextBox.Text.Trim();

            if (!Page.IsValid || invoiceNumber.Length == 0 || invoiceNumber.Length > 100 ||
                !int.TryParse(CustomerDropDown.SelectedValue, out customerId) || customerId <= 0 ||
                !int.TryParse(ProjectDropDown.SelectedValue, out projectId) || projectId <= 0 ||
                !decimal.TryParse(TotalAmountTextBox.Text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out totalAmount) ||
                totalAmount <= 0 || totalAmount > 9999999999999999.99m ||
                !DateTime.TryParseExact(InvoiceDateTextBox.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out invoiceDate))
            {
                ShowMessage("Enter a valid customer, related project, invoice number, date and positive amount.", false);
                return;
            }

            const string sql = @"INSERT INTO Invoices (CustomerID, ProjectID, InvoiceNumber, InvoiceDate, TotalAmount)
                                 SELECT @CustomerID, p.ProjectID, @InvoiceNumber, @InvoiceDate, @TotalAmount
                                 FROM Projects p
                                 WHERE p.ProjectID = @ProjectID AND p.CustomerID = @CustomerID";
            try
            {
                int affected = DbHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@CustomerID", SqlDbType.Int) { Value = customerId },
                    new SqlParameter("@ProjectID", SqlDbType.Int) { Value = projectId },
                    new SqlParameter("@InvoiceNumber", SqlDbType.NVarChar, 100) { Value = invoiceNumber },
                    new SqlParameter("@InvoiceDate", SqlDbType.Date) { Value = invoiceDate.Date },
                    new SqlParameter("@TotalAmount", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = totalAmount });
                if (affected != 1)
                {
                    ShowMessage("The selected project does not belong to that customer. No invoice was created.", false);
                    return;
                }
            }
            catch (SqlException)
            {
                ShowMessage("The invoice could not be created. Please verify the invoice number and try again.", false);
                return;
            }

            InvoiceNumberTextBox.Text = string.Empty;
            TotalAmountTextBox.Text = string.Empty;
            ShowMessage("Invoice created successfully.", true);
            BindInvoices();
        }

        private void BindCustomers()
        {
            try
            {
                DataTable customers = DbHelper.ExecuteTable(
                    "SELECT CustomerID, FullName, Email FROM Customers ORDER BY FullName, CustomerID");
                CustomerDropDown.DataSource = customers;
                CustomerDropDown.DataTextField = "FullName";
                CustomerDropDown.DataValueField = "CustomerID";
                CustomerDropDown.DataBind();
                CustomerDropDown.Items.Insert(0, new ListItem("-- Select customer --", string.Empty));
                CreateInvoiceButton.Enabled = customers.Rows.Count > 0;
                if (customers.Rows.Count == 0)
                    ShowMessage("There are no customers available for invoice creation.", true);
            }
            catch (SqlException)
            {
                CreateInvoiceButton.Enabled = false;
                ShowMessage("Customers could not be loaded. Please try again.", false);
            }
        }

        private void BindProjects()
        {
            ProjectDropDown.Items.Clear();
            int customerId;
            if (!int.TryParse(CustomerDropDown.SelectedValue, out customerId) || customerId <= 0)
            {
                ProjectDropDown.Items.Add(new ListItem("-- Select a customer first --", string.Empty));
                return;
            }

            try
            {
                DataTable projects = DbHelper.ExecuteTable(
                    "SELECT ProjectID, ProjectName FROM Projects WHERE CustomerID = @CustomerID ORDER BY ProjectName, ProjectID",
                    new SqlParameter("@CustomerID", SqlDbType.Int) { Value = customerId });
                ProjectDropDown.DataSource = projects;
                ProjectDropDown.DataTextField = "ProjectName";
                ProjectDropDown.DataValueField = "ProjectID";
                ProjectDropDown.DataBind();
                ProjectDropDown.Items.Insert(0, new ListItem(
                    projects.Rows.Count == 0 ? "No projects for this customer" : "-- Select project --", string.Empty));
            }
            catch (SqlException)
            {
                ProjectDropDown.Items.Add(new ListItem("Projects could not be loaded", string.Empty));
                ShowMessage("Projects could not be loaded. Please try again.", false);
            }
        }

        private void BindInvoices()
        {
            try
            {
                InvoicesGrid.DataSource = DbHelper.ExecuteTable(
                    @"SELECT TOP 100 i.InvoiceNumber, c.FullName AS CustomerName, p.ProjectName,
                             i.InvoiceDate, i.TotalAmount, i.PaymentStatus, payment.PaymentDate
                      FROM Invoices i
                      INNER JOIN Customers c ON c.CustomerID = i.CustomerID
                      INNER JOIN Projects p ON p.ProjectID = i.ProjectID AND p.CustomerID = i.CustomerID
                      OUTER APPLY (SELECT TOP 1 PaymentDate FROM Payments WHERE InvoiceID = i.InvoiceID
                                   ORDER BY PaymentDate DESC, PaymentID DESC) payment
                      ORDER BY i.InvoiceDate DESC, i.InvoiceID DESC");
                InvoicesGrid.DataBind();
            }
            catch (SqlException)
            {
                ShowMessage("Invoices could not be loaded. Please try again.", false);
            }
        }

        private void ShowMessage(string message, bool success)
        {
            MessageLabel.Text = message;
            MessageLabel.CssClass = success ? "d-block mb-3 text-success" : "alert alert-danger d-block mb-3";
        }
    }
}
