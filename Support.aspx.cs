using System;
using System.Data;
using System.Data.SqlClient;
using SolarSync.Common;

namespace SolarSync
{
    public partial class Support : CustomerPage
    {
        protected void Page_Load(object sender, EventArgs e) { if (!IsPostBack) LoadRequests(); }
        private void LoadRequests() { const string sql = "SELECT Subject, Message, Status, CreatedDate FROM SupportRequests WHERE CustomerID = @CustomerID ORDER BY CreatedDate DESC"; using (SqlConnection connection = DbHelper.GetConnection()) using (SqlDataAdapter adapter = new SqlDataAdapter(DbHelper.CreateCommand(connection, sql, new SqlParameter("@CustomerID", CustomerId)))) { DataTable table = new DataTable(); adapter.Fill(table); SupportGrid.DataSource = table; SupportGrid.DataBind(); } }
        protected void SubmitButton_Click(object sender, EventArgs e) { if (!Page.IsValid) return; const string sql = "INSERT INTO SupportRequests (CustomerID, Subject, Message) VALUES (@CustomerID, @Subject, @Message)"; using (SqlConnection connection = DbHelper.GetConnection()) using (SqlCommand command = DbHelper.CreateCommand(connection, sql, new SqlParameter("@CustomerID", CustomerId), new SqlParameter("@Subject", SubjectTextBox.Text.Trim()), new SqlParameter("@Message", SupportMessageTextBox.Text.Trim()))) { connection.Open(); command.ExecuteNonQuery(); SubjectTextBox.Text = ""; SupportMessageTextBox.Text = ""; ShowMessage(MessageLabel, "Your support request was sent.", true); LoadRequests(); } }
    }
}
