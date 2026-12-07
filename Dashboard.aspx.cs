using System;
using System.Data;
using System.Data.SqlClient;
using SolarSync.Common;

namespace SolarSync
{
    public partial class AdminDashboard : System.Web.UI.Page
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            int userId;
            if (!int.TryParse(Convert.ToString(Session["UserID"]), out userId) || userId <= 0 ||
                !string.Equals(Convert.ToString(Session["Role"]), "Admin", StringComparison.OrdinalIgnoreCase))
            {
                Response.Redirect("~/Public/Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            int userId;
            if (!int.TryParse(Convert.ToString(Session["UserID"]), out userId) || userId <= 0 ||
                !string.Equals(Convert.ToString(Session["Role"]), "Admin", StringComparison.OrdinalIgnoreCase) || IsPostBack)
                return;

            try
            {
                CustomersLabel.Text = Convert.ToString(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM Customers"));
                ProjectsLabel.Text = Convert.ToString(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM Projects"));
                PendingProjectsLabel.Text = Convert.ToString(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM Projects WHERE Status = N'Pending'"));
                CompletedProjectsLabel.Text = Convert.ToString(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM Projects WHERE Status = N'Completed'"));
                ServiceRequestsLabel.Text = Convert.ToString(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM ServiceRequests"));
                PendingServiceRequestsLabel.Text = Convert.ToString(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM ServiceRequests WHERE Status = N'Pending'"));
                InvoicesLabel.Text = Convert.ToString(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM Invoices"));

                const string projectsSql = @"SELECT TOP 5 p.ProjectName, c.FullName AS CustomerName, p.Location, p.Status
                                             FROM Projects p
                                             INNER JOIN Customers c ON c.CustomerID = p.CustomerID
                                             ORDER BY p.CreatedDate DESC";
                DataTable projects = DbHelper.ExecuteTable(projectsSql);
                ProjectsGrid.DataSource = projects;
                ProjectsGrid.DataBind();

                const string customersSql = @"SELECT TOP 5 FullName, Email, CreatedDate
                                              FROM Customers
                                              ORDER BY CreatedDate DESC";
                DataTable customers = DbHelper.ExecuteTable(customersSql);
                CustomersGrid.DataSource = customers;
                CustomersGrid.DataBind();
            }
            catch (SqlException)
            {
                StatusLabel.Text = "Dashboard data could not be loaded. Please contact your database administrator.";
                StatusLabel.CssClass = "alert alert-danger d-block mt-3";
            }
        }
    }
}
