using System;
using System.Data;
using System.Data.SqlClient;
using SolarSync.Common;

namespace SolarSync
{
    public partial class ServiceRequest : CustomerPage
    {
        protected void Page_Load(object sender, EventArgs e) { if (!IsPostBack) { LoadProjects(); LoadRequests(); } }
        private void LoadProjects()
        {
            const string sql = "SELECT ProjectID, ProjectName FROM Projects WHERE CustomerID = @CustomerID ORDER BY ProjectName";
            using (SqlConnection connection = DbHelper.GetConnection()) using (SqlDataAdapter adapter = new SqlDataAdapter(DbHelper.CreateCommand(connection, sql, new SqlParameter("@CustomerID", CustomerId)))) { DataTable table = new DataTable(); adapter.Fill(table); ProjectDropDown.DataSource = table; ProjectDropDown.DataTextField = "ProjectName"; ProjectDropDown.DataValueField = "ProjectID"; ProjectDropDown.DataBind(); ProjectDropDown.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select project --", "")); }
        }
        private void LoadRequests()
        {
            const string sql = "SELECT sr.ServiceRequestID, p.ProjectName, sr.ServiceType, sr.IssueDescription, sr.Status, sr.CreatedDate FROM ServiceRequests sr INNER JOIN Projects p ON p.ProjectID = sr.ProjectID WHERE sr.CustomerID = @CustomerID ORDER BY sr.CreatedDate DESC";
            using (SqlConnection connection = DbHelper.GetConnection()) using (SqlDataAdapter adapter = new SqlDataAdapter(DbHelper.CreateCommand(connection, sql, new SqlParameter("@CustomerID", CustomerId)))) { DataTable table = new DataTable(); adapter.Fill(table); RequestsGrid.DataSource = table; RequestsGrid.DataBind(); }
        }
        protected void SubmitButton_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;
            const string sql = "INSERT INTO ServiceRequests (CustomerID, ProjectID, ServiceType, IssueDescription) SELECT @CustomerID, ProjectID, @ServiceType, @IssueDescription FROM Projects WHERE ProjectID = @ProjectID AND CustomerID = @CustomerID";
            using (SqlConnection connection = DbHelper.GetConnection()) using (SqlCommand command = DbHelper.CreateCommand(connection, sql, new SqlParameter("@CustomerID", CustomerId), new SqlParameter("@ProjectID", Convert.ToInt32(ProjectDropDown.SelectedValue)), new SqlParameter("@ServiceType", ServiceTypeDropDown.SelectedValue), new SqlParameter("@IssueDescription", IssueTextBox.Text.Trim()))) { connection.Open(); if (command.ExecuteNonQuery() == 1) { ShowMessage(MessageLabel, "Service request submitted.", true); IssueTextBox.Text = ""; LoadRequests(); } else ShowMessage(MessageLabel, "The selected project is not available.", false); }
        }
    }
}
