using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using SolarSync.Common;

namespace SolarSync
{
    public partial class Billing : CustomerPage
    {
        protected void Page_Load(object sender, EventArgs e) { if (!IsPostBack) LoadInvoices(); }
        private void LoadInvoices() { const string sql = "SELECT i.InvoiceID, i.InvoiceNumber, p.ProjectName, i.InvoiceDate, i.TotalAmount, i.PaymentStatus, pay.PaymentDate FROM Invoices i INNER JOIN Projects p ON p.ProjectID = i.ProjectID LEFT JOIN Payments pay ON pay.InvoiceID = i.InvoiceID WHERE i.CustomerID = @CustomerID ORDER BY i.InvoiceDate DESC"; using (SqlConnection connection = DbHelper.GetConnection()) using (SqlDataAdapter adapter = new SqlDataAdapter(DbHelper.CreateCommand(connection, sql, new SqlParameter("@CustomerID", CustomerId)))) { DataTable table = new DataTable(); adapter.Fill(table); InvoicesGrid.DataSource = table; InvoicesGrid.DataBind(); } }
        protected void InvoicesGrid_RowCommand(object sender, GridViewCommandEventArgs e) { if (e.CommandName == "DownloadInvoice") ShowMessage(MessageLabel, "PDF download requires an approved PDF library. No file was generated.", false); }
    }
}
