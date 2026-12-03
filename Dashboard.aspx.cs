using System;
using System.Data;
using System.Data.SqlClient;
using SolarSync.Common;

namespace SolarSync
{
    public partial class Dashboard : CustomerPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) LoadDashboard();
        }

        private void LoadDashboard()
        {
            const string countSql = "SELECT COUNT(1) AS TotalProjects, SUM(CASE WHEN Status <> 'Completed' THEN 1 ELSE 0 END) AS PendingProjects, SUM(CASE WHEN Status = 'Completed' THEN 1 ELSE 0 END) AS CompletedProjects FROM Projects WHERE CustomerID = @CustomerID";
            const string projectsSql = "SELECT TOP 5 ProjectID, ProjectName, Location, Status FROM Projects WHERE CustomerID = @CustomerID ORDER BY ProjectID DESC";
            const string notificationsSql = "SELECT TOP 5 Message, CreatedDate FROM Notifications WHERE CustomerID = @CustomerID ORDER BY CreatedDate DESC";
            using (SqlConnection connection = DbHelper.GetConnection())
            {
                connection.Open();
                using (SqlCommand command = DbHelper.CreateCommand(connection, countSql, new SqlParameter("@CustomerID", CustomerId)))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        TotalProjectsLabel.Text = Convert.ToString(reader["TotalProjects"]);
                        PendingProjectsLabel.Text = Convert.ToString(reader["PendingProjects"] == DBNull.Value ? 0 : reader["PendingProjects"]);
                        CompletedProjectsLabel.Text = Convert.ToString(reader["CompletedProjects"] == DBNull.Value ? 0 : reader["CompletedProjects"]);
                    }
                }
                using (SqlDataAdapter adapter = new SqlDataAdapter(DbHelper.CreateCommand(connection, projectsSql, new SqlParameter("@CustomerID", CustomerId))))
                {
                    DataTable projects = new DataTable(); adapter.Fill(projects); RecentProjectsGrid.DataSource = projects; RecentProjectsGrid.DataBind();
                }
                using (SqlDataAdapter adapter = new SqlDataAdapter(DbHelper.CreateCommand(connection, notificationsSql, new SqlParameter("@CustomerID", CustomerId))))
                {
                    DataTable notifications = new DataTable(); adapter.Fill(notifications); NotificationsRepeater.DataSource = notifications; NotificationsRepeater.DataBind();
                }
            }
        }
    }
}
