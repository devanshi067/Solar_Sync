using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI.WebControls;
using SolarSync.Common;

namespace SolarSync
{
    public partial class AdminProjects : System.Web.UI.Page
    {
        private int SelectedProjectId
        {
            get { return ViewState["SelectedProjectId"] == null ? 0 : Convert.ToInt32(ViewState["SelectedProjectId"]); }
            set { ViewState["SelectedProjectId"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindCustomers();
                BindStatusFilter();
                BindProjects(string.Empty, string.Empty);
            }
        }

        protected void AddProjectButton_Click(object sender, EventArgs e)
        {
            Page.Validate("AddProject");
            int customerId;
            decimal capacity = 0;
            DateTime installationDate = DateTime.MinValue;
            string projectName = ProjectNameTextBox.Text.Trim();
            string location = LocationTextBox.Text.Trim();
            string capacityText = SystemCapacityTextBox.Text.Trim();
            string installationDateText = InstallationDateTextBox.Text.Trim();

            if (!Page.IsValid || !int.TryParse(CustomerDropDown.SelectedValue, out customerId) || customerId <= 0 ||
                projectName.Length == 0 || projectName.Length > 150 || location.Length > 300 ||
                (capacityText.Length > 0 && (!decimal.TryParse(capacityText, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out capacity) || capacity <= 0 || capacity > 99999999.99m)) ||
                (installationDateText.Length > 0 && !DateTime.TryParseExact(installationDateText, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out installationDate)))
            {
                ShowMessage("Enter a valid customer, project name, and optional location, capacity and installation date.", false);
                return;
            }

            const string sql = @"INSERT INTO Projects (CustomerID, ProjectName, Location, SystemCapacity, InstallationDate)
                                 SELECT CustomerID, @ProjectName, @Location, @SystemCapacity, @InstallationDate
                                 FROM Customers WHERE CustomerID = @CustomerID";
            try
            {
                int affected = DbHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@CustomerID", SqlDbType.Int) { Value = customerId },
                    new SqlParameter("@ProjectName", SqlDbType.NVarChar, 150) { Value = projectName },
                    new SqlParameter("@Location", SqlDbType.NVarChar, 300) { Value = location.Length == 0 ? (object)DBNull.Value : location },
                    new SqlParameter("@SystemCapacity", SqlDbType.Decimal) { Precision = 10, Scale = 2, Value = capacityText.Length == 0 ? (object)DBNull.Value : capacity },
                    new SqlParameter("@InstallationDate", SqlDbType.Date) { Value = installationDateText.Length == 0 ? (object)DBNull.Value : installationDate.Date });
                if (affected != 1)
                {
                    ShowMessage("The selected customer was not found. No project was created.", false);
                    return;
                }
            }
            catch (SqlException)
            {
                ShowMessage("The project could not be created. Please verify the details and try again.", false);
                return;
            }

            ProjectNameTextBox.Text = string.Empty;
            LocationTextBox.Text = string.Empty;
            SystemCapacityTextBox.Text = string.Empty;
            InstallationDateTextBox.Text = string.Empty;
            ShowMessage("Project created successfully with Pending status.", true);
            BindProjects(SearchTextBox.Text.Trim(), StatusFilterDropDown.SelectedValue);
        }

        private void BindCustomers()
        {
            try
            {
                DataTable customers = DbHelper.ExecuteTable("SELECT CustomerID, FullName FROM Customers ORDER BY FullName, CustomerID");
                CustomerDropDown.DataSource = customers;
                CustomerDropDown.DataTextField = "FullName";
                CustomerDropDown.DataValueField = "CustomerID";
                CustomerDropDown.DataBind();
                CustomerDropDown.Items.Insert(0, new ListItem("-- Select customer --", string.Empty));
                AddProjectButton.Enabled = customers.Rows.Count > 0;
                if (customers.Rows.Count == 0)
                    ShowMessage("There are no customers available for project creation.", true);
            }
            catch (SqlException)
            {
                AddProjectButton.Enabled = false;
                ShowMessage("Customers could not be loaded. Project creation is unavailable.", false);
            }
        }

        protected void SearchButton_Click(object sender, EventArgs e)
        {
            string search = SearchTextBox.Text.Trim();
            if (search.Length > 300)
            {
                ShowMessage("Search text is too long.", false);
                return;
            }

            ProjectDetailsPanel.Visible = false;
            BindProjects(search, StatusFilterDropDown.SelectedValue);
        }

        protected void ClearButton_Click(object sender, EventArgs e)
        {
            SearchTextBox.Text = string.Empty;
            StatusFilterDropDown.SelectedIndex = 0;
            ProjectDetailsPanel.Visible = false;
            ShowMessage(string.Empty, true);
            BindProjects(string.Empty, string.Empty);
        }

        protected void ProjectsGrid_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "ViewProject")
                return;

            int projectId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out projectId) || projectId <= 0)
            {
                ShowMessage("Select a valid project.", false);
                return;
            }

            LoadProject(projectId);
        }

        protected void SaveStatusButton_Click(object sender, EventArgs e)
        {
            Page.Validate("ProjectStatus");
            string status = StatusTextBox.Text.Trim();
            if (!Page.IsValid || status.Length == 0 || status.Length > 50 || SelectedProjectId <= 0)
                return;

            const string sql = "UPDATE Projects SET Status = @Status WHERE ProjectID = @ProjectID";
            try
            {
                using (SqlConnection connection = SolarSync.Common.DbHelper.GetConnection())
                using (SqlCommand command = SolarSync.Common.DbHelper.CreateCommand(connection, sql,
                    new SqlParameter("@Status", SqlDbType.NVarChar, 50) { Value = status },
                    new SqlParameter("@ProjectID", SqlDbType.Int) { Value = SelectedProjectId }))
                {
                    connection.Open();
                    if (command.ExecuteNonQuery() != 1)
                    {
                        ProjectDetailsPanel.Visible = false;
                        ShowMessage("Project not found; status was not changed.", false);
                        return;
                    }
                }
            }
            catch (SqlException)
            {
                ShowMessage("Project status could not be updated. Please try again.", false);
                return;
            }

            ShowMessage("Project status updated.", true);
            LoadProject(SelectedProjectId);
            BindProjects(SearchTextBox.Text.Trim(), StatusFilterDropDown.SelectedValue);
        }

        private void BindStatusFilter()
        {
            const string sql = "SELECT DISTINCT Status FROM Projects ORDER BY Status";
            try
            {
                DataTable statuses = SolarSync.Common.DbHelper.ExecuteTable(sql);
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
                ShowMessage("Project status filters could not be loaded.", false);
            }
        }

        private void BindProjects(string search, string status)
        {
            const string sql = @"SELECT p.ProjectID, p.ProjectName, c.FullName AS CustomerName,
                                        p.Location, p.CreatedDate, p.Status
                                 FROM Projects p
                                 INNER JOIN Customers c ON c.CustomerID = p.CustomerID
                                 WHERE (@Search = N'' OR p.ProjectName LIKE N'%' + @Search + N'%'
                                        OR p.Location LIKE N'%' + @Search + N'%'
                                        OR c.FullName LIKE N'%' + @Search + N'%')
                                   AND (@Status = N'' OR p.Status = @Status)
                                 ORDER BY p.CreatedDate DESC, p.ProjectID DESC";
            try
            {
                DataTable projects = SolarSync.Common.DbHelper.ExecuteTable(sql,
                    new SqlParameter("@Search", SqlDbType.NVarChar, 300) { Value = search },
                    new SqlParameter("@Status", SqlDbType.NVarChar, 50) { Value = status });
                ProjectsGrid.DataSource = projects;
                ProjectsGrid.DataBind();
                if (projects.Rows.Count == 0)
                    ShowMessage("No projects match the selected filters.", true);
                else if (MessageLabel.CssClass.Contains("alert-danger"))
                    ShowMessage(string.Empty, true);
            }
            catch (SqlException)
            {
                ShowMessage("Projects could not be loaded. Please try again.", false);
            }
        }

        private void LoadProject(int projectId)
        {
            const string sql = @"SELECT p.ProjectID, p.ProjectName, p.Location, p.SystemCapacity,
                                        p.CreatedDate, p.InstallationDate, p.Status,
                                        p.AssignedTechnician, p.InstallationDetails, p.ProgressNotes,
                                        c.FullName AS CustomerName
                                 FROM Projects p
                                 INNER JOIN Customers c ON c.CustomerID = p.CustomerID
                                 WHERE p.ProjectID = @ProjectID";
            try
            {
                DataTable project = SolarSync.Common.DbHelper.ExecuteTable(sql,
                    new SqlParameter("@ProjectID", SqlDbType.Int) { Value = projectId });
                if (project.Rows.Count != 1)
                {
                    ProjectDetailsPanel.Visible = false;
                    ShowMessage("Project not found.", false);
                    return;
                }

                DataRow row = project.Rows[0];
                SelectedProjectId = projectId;
                DetailProjectNameLabel.Text = Encode(row["ProjectName"]);
                DetailCustomerLabel.Text = Encode(row["CustomerName"]);
                DetailLocationLabel.Text = OptionalText(row["Location"]);
                DetailCapacityLabel.Text = row["SystemCapacity"] == DBNull.Value ? "Not specified" : Convert.ToString(row["SystemCapacity"]) + " kW";
                DetailCreatedLabel.Text = Convert.ToDateTime(row["CreatedDate"]).ToString("dd MMM yyyy");
                DetailInstallationDateLabel.Text = row["InstallationDate"] == DBNull.Value ? "Not scheduled" : Convert.ToDateTime(row["InstallationDate"]).ToString("dd MMM yyyy");
                DetailTechnicianLabel.Text = OptionalText(row["AssignedTechnician"]);
                DetailInstallationLabel.Text = OptionalText(row["InstallationDetails"]);
                DetailProgressLabel.Text = OptionalText(row["ProgressNotes"]);
                StatusTextBox.Text = Convert.ToString(row["Status"]);
                ProjectDetailsPanel.Visible = true;
                if (MessageLabel.CssClass.Contains("alert-danger"))
                    ShowMessage(string.Empty, true);
            }
            catch (SqlException)
            {
                ProjectDetailsPanel.Visible = false;
                ShowMessage("Project details could not be loaded. Please try again.", false);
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
