using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using SolarSync.Common;

namespace SolarSync
{
    public partial class AdminInstallations : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadInstallations();
        }

        private void LoadInstallations()
        {
            const string sql = @"SELECT p.ProjectName, c.FullName AS CustomerName, p.Location,
                                        p.Status, p.InstallationDate, p.AssignedTechnician,
                                        p.InstallationDetails, p.ProgressNotes
                                 FROM Projects p
                                 INNER JOIN Customers c ON c.CustomerID = p.CustomerID
                                 ORDER BY p.CreatedDate DESC, p.ProjectID DESC";
            try
            {
                DataTable installations = DbHelper.ExecuteTable(sql);
                InstallationsGrid.DataSource = installations;
                InstallationsGrid.DataBind();
                if (installations.Rows.Count == 0)
                    ShowMessage("No project installation information is available.", true);
            }
            catch (SqlException)
            {
                ShowMessage("Project installation information could not be loaded. Please try again.", false);
            }
        }

        private void ShowMessage(string message, bool success)
        {
            MessageLabel.Text = message;
            MessageLabel.CssClass = success ? "d-block mb-3 text-muted" : "alert alert-danger d-block mb-3";
        }
    }
}
