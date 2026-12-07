using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using SolarSync.Common;

namespace SolarSync
{
    public partial class AdminServiceRequests : Page
    {
        private int SelectedRequestId
        {
            get { return ViewState["SelectedRequestId"] == null ? 0 : Convert.ToInt32(ViewState["SelectedRequestId"]); }
            set { ViewState["SelectedRequestId"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindStatusFilter();
                BindRequests(string.Empty, string.Empty);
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

            RequestDetailsPanel.Visible = false;
            BindRequests(search, StatusFilterDropDown.SelectedValue);
        }

        protected void ClearButton_Click(object sender, EventArgs e)
        {
            SearchTextBox.Text = string.Empty;
            StatusFilterDropDown.SelectedIndex = 0;
            RequestDetailsPanel.Visible = false;
            ShowMessage(string.Empty, true);
            BindRequests(string.Empty, string.Empty);
        }

        protected void RequestsGrid_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "ViewRequest")
                return;

            int requestId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out requestId) || requestId <= 0)
            {
                ShowMessage("Select a valid service request.", false);
                return;
            }

            LoadRequest(requestId);
        }

        protected void SaveStatusButton_Click(object sender, EventArgs e)
        {
            Page.Validate("RequestStatus");
            string status = StatusTextBox.Text.Trim();
            if (!Page.IsValid || status.Length == 0 || status.Length > 50 || SelectedRequestId <= 0)
                return;

            const string sql = "UPDATE ServiceRequests SET Status = @Status WHERE ServiceRequestID = @RequestID";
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
                        RequestDetailsPanel.Visible = false;
                        ShowMessage("Service request not found; status was not changed.", false);
                        return;
                    }
                }
            }
            catch (SqlException)
            {
                ShowMessage("Service request status could not be updated. Please try again.", false);
                return;
            }

            int requestId = SelectedRequestId;
            ShowMessage("Service request status updated.", true);
            LoadRequest(requestId);
            BindRequests(SearchTextBox.Text.Trim(), StatusFilterDropDown.SelectedValue);
        }

        private void BindStatusFilter()
        {
            const string sql = "SELECT DISTINCT Status FROM ServiceRequests ORDER BY Status";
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
                ShowMessage("Request status filters could not be loaded.", false);
            }
        }

        private void BindRequests(string search, string status)
        {
            const string sql = @"SELECT sr.ServiceRequestID, c.FullName AS CustomerName,
                                        p.ProjectName, sr.ServiceType, sr.Status, sr.CreatedDate
                                 FROM ServiceRequests sr
                                 INNER JOIN Customers c ON c.CustomerID = sr.CustomerID
                                 INNER JOIN Projects p ON p.ProjectID = sr.ProjectID
                                 WHERE (@Search = N'' OR c.FullName LIKE N'%' + @Search + N'%'
                                        OR c.Email LIKE N'%' + @Search + N'%'
                                        OR p.ProjectName LIKE N'%' + @Search + N'%'
                                        OR sr.ServiceType LIKE N'%' + @Search + N'%'
                                        OR sr.IssueDescription LIKE N'%' + @Search + N'%')
                                   AND (@Status = N'' OR sr.Status = @Status)
                                 ORDER BY sr.CreatedDate DESC, sr.ServiceRequestID DESC";
            try
            {
                DataTable requests = DbHelper.ExecuteTable(sql,
                    new SqlParameter("@Search", SqlDbType.NVarChar, 2000) { Value = search },
                    new SqlParameter("@Status", SqlDbType.NVarChar, 50) { Value = status });
                RequestsGrid.DataSource = requests;
                RequestsGrid.DataBind();
                if (requests.Rows.Count == 0)
                    ShowMessage("No service requests match the selected filters.", true);
                else if (MessageLabel.CssClass.Contains("alert-danger"))
                    ShowMessage(string.Empty, true);
            }
            catch (SqlException)
            {
                ShowMessage("Service requests could not be loaded. Please try again.", false);
            }
        }

        private void LoadRequest(int requestId)
        {
            const string sql = @"SELECT sr.ServiceRequestID, sr.ServiceType, sr.IssueDescription,
                                        sr.Status, sr.CreatedDate, c.FullName AS CustomerName,
                                        c.Email, p.ProjectName, p.Location
                                 FROM ServiceRequests sr
                                 INNER JOIN Customers c ON c.CustomerID = sr.CustomerID
                                 INNER JOIN Projects p ON p.ProjectID = sr.ProjectID
                                 WHERE sr.ServiceRequestID = @RequestID";
            try
            {
                DataTable request = DbHelper.ExecuteTable(sql,
                    new SqlParameter("@RequestID", SqlDbType.Int) { Value = requestId });
                if (request.Rows.Count != 1)
                {
                    RequestDetailsPanel.Visible = false;
                    ShowMessage("Service request not found.", false);
                    return;
                }

                DataRow row = request.Rows[0];
                SelectedRequestId = requestId;
                DetailCustomerLabel.Text = Encode(row["CustomerName"]);
                DetailEmailLabel.Text = Encode(row["Email"]);
                DetailProjectLabel.Text = Encode(row["ProjectName"]);
                DetailLocationLabel.Text = OptionalText(row["Location"]);
                DetailTypeLabel.Text = Encode(row["ServiceType"]);
                DetailDateLabel.Text = Convert.ToDateTime(row["CreatedDate"]).ToString("dd MMM yyyy HH:mm");
                DetailDescriptionLabel.Text = Encode(row["IssueDescription"]);
                StatusTextBox.Text = Convert.ToString(row["Status"]);
                RequestDetailsPanel.Visible = true;
                if (MessageLabel.CssClass.Contains("alert-danger"))
                    ShowMessage(string.Empty, true);
            }
            catch (SqlException)
            {
                RequestDetailsPanel.Visible = false;
                ShowMessage("Service request details could not be loaded. Please try again.", false);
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
