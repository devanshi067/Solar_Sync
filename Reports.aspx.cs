using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using SolarSync.Common;

namespace SolarSync
{
    public partial class AdminReports : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadReports();
        }

        private void LoadReports()
        {
            try
            {
                CustomersTotalLabel.Text = ReadCount("SELECT COUNT(1) FROM Customers");
                ProjectsTotalLabel.Text = ReadCount("SELECT COUNT(1) FROM Projects");
                ServiceRequestsTotalLabel.Text = ReadCount("SELECT COUNT(1) FROM ServiceRequests");
                InvoicesTotalLabel.Text = ReadCount("SELECT COUNT(1) FROM Invoices");
                PaymentsTotalLabel.Text = ReadCount("SELECT COUNT(1) FROM Payments");

                object invoicedAmount = DbHelper.ExecuteScalar("SELECT COALESCE(SUM(TotalAmount), 0) FROM Invoices");
                InvoicedAmountLabel.Text = Convert.ToDecimal(invoicedAmount).ToString("C2");

                object latestPayment = DbHelper.ExecuteScalar("SELECT MAX(PaymentDate) FROM Payments");
                LatestPaymentDateLabel.Text = latestPayment == null || latestPayment == DBNull.Value
                    ? "No payment date recorded"
                    : Convert.ToDateTime(latestPayment).ToString("dd MMM yyyy");

                ProjectStatusGrid.DataSource = DbHelper.ExecuteTable(
                    @"SELECT Status, COUNT(1) AS ProjectCount
                      FROM Projects
                      GROUP BY Status
                      ORDER BY Status");
                ProjectStatusGrid.DataBind();

                ServiceRequestSummaryGrid.DataSource = DbHelper.ExecuteTable(
                    @"SELECT ServiceType, Status, COUNT(1) AS RequestCount
                      FROM ServiceRequests
                      GROUP BY ServiceType, Status
                      ORDER BY ServiceType, Status");
                ServiceRequestSummaryGrid.DataBind();

                RecentProjectsGrid.DataSource = DbHelper.ExecuteTable(
                    @"SELECT TOP 10 p.ProjectName, c.FullName AS CustomerName, p.Status, p.CreatedDate
                      FROM Projects p
                      INNER JOIN Customers c ON c.CustomerID = p.CustomerID
                      ORDER BY p.CreatedDate DESC, p.ProjectID DESC");
                RecentProjectsGrid.DataBind();

                RecentCustomersGrid.DataSource = DbHelper.ExecuteTable(
                    @"SELECT TOP 10 FullName, Email, CreatedDate
                      FROM Customers
                      ORDER BY CreatedDate DESC, CustomerID DESC");
                RecentCustomersGrid.DataBind();
            }
            catch (SqlException)
            {
                ShowError("Report data could not be loaded. Please try again or contact your database administrator.");
            }
        }

        private string ReadCount(string sql)
        {
            object value = DbHelper.ExecuteScalar(sql);
            return value == null || value == DBNull.Value ? "0" : Convert.ToString(value);
        }

        private void ShowError(string message)
        {
            MessageLabel.Text = message;
            MessageLabel.CssClass = "alert alert-danger d-block mb-3";
        }
    }
}
