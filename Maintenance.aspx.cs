using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using SolarSync.Common;

namespace SolarSync
{
    public partial class AdminMaintenance : Page
    {
        private int SelectedRequestId
        {
            get { return ViewState["SelectedMaintenanceRequestId"] == null ? 0 : Convert.ToInt32(ViewState["SelectedMaintenanceRequestId"]); }
            set { ViewState["SelectedMaintenanceRequestId"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindStatusFilter();
                BindMaintenance(string.Empty, string.Empty);
            }
        }

        protected void SearchButton_Click(object sender, EventArgs e)
        {
            string search = SearchTextBox.Text.Trim();
            if (search.Length > 2000)
            {
                ShowMessage("Search text is too long.", false);
                return;
            }

            MaintenanceDetailsPanel.Visible = false;
            BindMaintenance(search, StatusFilterDropDown.SelectedValue);
        }

        protected void ClearButton_Click(object sender, EventArgs e)
        {
            SearchTextBox.Text = string.Empty;
            StatusFilterDropDown.SelectedIndex = 0;
            MaintenanceDetailsPanel.Visible = false;
            ShowMessage(string.Empty, true);
            BindMaintenance(string.Empty, string.Empty);
        }

        protected void MaintenanceGrid_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "ViewMaintenance")
                return;

            int requestId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out requestId) || requestId <= 0)
            {
                ShowMessage("Select a valid maintenance request.", false);
                return;
            }

            LoadMaintenance(requestId);
        }

        protected void SaveStatusButton_Click(object sender, EventArgs e)
        {
            Page.Validate("MaintenanceStatus");
            string status = StatusTextBox.Text.Trim();
            if (!Page.IsValid || status.Length == 0 || status.Length > 50 || SelectedRequestId <= 0)
                return;

            const string sql = @"UPDATE ServiceRequests
                                 SET Status = @Status
                                 WHERE ServiceRequestID = @RequestID
                                   AND ServiceType = N'Maintenance'";
            try
            {
                using (SqlConnection connection = DbHelper.GetConnection())
                using (SqlCommand command = DbHelper.CreateCommand(connection, sql,
                    new SqlParameter("@Status", SqlDbType.NVarChar, 50) { Value = status },
                    new SqlParameter("@RequestID", SqlDbType.Int) { Value = SelectedRequestId }))
                {
                    connection.Open();
                    if (command.ExecuteNonQuery() != 1)
                    {
                        MaintenanceDetailsPanel.Visible = false;
                        ShowMessage("Maintenance request not found; status was not changed.", false);
                        return;
                    }
                }
            }
            catch (SqlException)
            {
                ShowMessage("Maintenance request status could not be updated. Please try again.", false);
                return;
            }

            int requestId = SelectedRequestId;
            ShowMessage("Maintenance request status updated.", true);
            LoadMaintenance(requestId);
            BindMaintenance(SearchTextBox.Text.Trim(), StatusFilterDropDown.SelectedValue);
        }

        private void BindStatusFilter()
        {
            const string sql = @"SELECT DISTINCT Status
                                 FROM ServiceRequests
                                 WHERE ServiceType = N'Maintenance'
                                 ORDER BY Status";
            try
            {
                DataTable statuses = DbHelper.ExecuteTable(sql);
                StatusFilterDropDown.Items.Clear();
                StatusFilterDropDown.Items.Add(new ListItem("All statuses", string.Empty));
                foreach (DataRow row in statuses.Rows)
                {
                    string status = Convert.ToString(row["Status"]);
                    if (!string.IsNullOrWhiteSpace(status))
                        StatusFilterDropDown.Items.Add(new ListItem(status, status));
                }
            }
            catch (SqlException)
            {
                ShowMessage("Maintenance request status filters could not be loaded.", false);
            }
        }

        private void BindMaintenance(string search, string status)
        {
            const string sql = @"SELECT sr.ServiceRequestID, c.FullName AS CustomerName,
                                        p.ProjectName, sr.IssueDescription, sr.Status, sr.CreatedDate
                                 FROM ServiceRequests sr
                                 INNER JOIN Customers c ON c.CustomerID = sr.CustomerID
                                 INNER JOIN Projects p ON p.ProjectID = sr.ProjectID
                                 WHERE sr.ServiceType = N'Maintenance'
                                   AND (@Search = N'' OR c.FullName LIKE N'%' + @Search + N'%'
                                        OR p.ProjectName LIKE N'%' + @Search + N'%'
                                        OR sr.IssueDescription LIKE N'%' + @Search + N'%')
                                   AND (@Status = N'' OR sr.Status = @Status)
                                 ORDER BY sr.CreatedDate DESC, sr.ServiceRequestID DESC";
            try
            {
                DataTable requests = DbHelper.ExecuteTable(sql,
                    new SqlParameter("@Search", SqlDbType.NVarChar, 2000) { Value = search },
                    new SqlParameter("@Status", SqlDbType.NVarChar, 50) { Value = status });
                MaintenanceGrid.DataSource = requests;
                MaintenanceGrid.DataBind();
                if (requests.Rows.Count == 0)
                    ShowMessage("No maintenance-type service requests match the selected filters.", true);
                else if (MessageLabel.CssClass.Contains("alert-danger"))
                    ShowMessage(string.Empty, true);
            }
            catch (SqlException)
            {
                ShowMessage("Maintenance requests could not be loaded. Please try again.", false);
            }
        }

        private void LoadMaintenance(int requestId)
        {
            const string sql = @"SELECT sr.ServiceRequestID, sr.IssueDescription, sr.Status,
                                        sr.CreatedDate, c.FullName AS CustomerName,
                                        p.ProjectName, p.Location
                                 FROM ServiceRequests sr
                                 INNER JOIN Customers c ON c.CustomerID = sr.CustomerID
                                 INNER JOIN Projects p ON p.ProjectID = sr.ProjectID
                                 WHERE sr.ServiceRequestID = @RequestID
                                   AND sr.ServiceType = N'Maintenance'";
            try
            {
                DataTable request = DbHelper.ExecuteTable(sql,
                    new SqlParameter("@RequestID", SqlDbType.Int) { Value = requestId });
                if (request.Rows.Count != 1)
                {
                    MaintenanceDetailsPanel.Visible = false;
                    ShowMessage("Maintenance request not found.", false);
                    return;
                }

                DataRow row = request.Rows[0];
                SelectedRequestId = requestId;
                DetailCustomerLabel.Text = Encode(row["CustomerName"]);
                DetailProjectLabel.Text = Encode(row["ProjectName"]);
                DetailLocationLabel.Text = OptionalText(row["Location"]);
                DetailDateLabel.Text = Convert.ToDateTime(row["CreatedDate"]).ToString("dd MMM yyyy HH:mm");
                DetailDescriptionLabel.Text = Encode(row["IssueDescription"]);
                StatusTextBox.Text = Convert.ToString(row["Status"]);
                MaintenanceDetailsPanel.Visible = true;
                if (MessageLabel.CssClass.Contains("alert-danger"))
                    ShowMessage(string.Empty, true);
            }
            catch (SqlException)
            {
                MaintenanceDetailsPanel.Visible = false;
                ShowMessage("Maintenance request details could not be loaded. Please try again.", false);
            }
        }

        private string OptionalText(object value)
        {
            return value == DBNull.Value || string.IsNullOrWhiteSpace(Convert.ToString(value))
                ? "Not provided"
                : Encode(value);
        }

        private string Encode(object value)
        {
            return Server.HtmlEncode(Convert.ToString(value));
        }

        private void ShowMessage(string message, bool success)
        {
            MessageLabel.Text = message;
            MessageLabel.CssClass = success ? "d-block mb-3 text-muted" : "alert alert-danger d-block mb-3";
        }
    }
}
