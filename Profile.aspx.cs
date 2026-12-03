using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using SolarSync.Common;

namespace SolarSync
{
    public partial class Profile : CustomerPage
    {
        protected void Page_Load(object sender, EventArgs e) { if (!IsPostBack) LoadProfile(); }
        private void LoadProfile() { const string sql = "SELECT c.FullName, u.Email, c.Phone, c.Address FROM Customers c INNER JOIN Users u ON u.UserID = c.UserID WHERE c.CustomerID = @CustomerID"; using (SqlConnection connection = DbHelper.GetConnection()) using (SqlCommand command = DbHelper.CreateCommand(connection, sql, new SqlParameter("@CustomerID", CustomerId))) { connection.Open(); using (SqlDataReader reader = command.ExecuteReader()) if (reader.Read()) { NameTextBox.Text = Convert.ToString(reader["FullName"]); EmailTextBox.Text = Convert.ToString(reader["Email"]); ConfirmEmailTextBox.Text = EmailTextBox.Text; PhoneTextBox.Text = Convert.ToString(reader["Phone"]); AddressTextBox.Text = Convert.ToString(reader["Address"]); } } }
        protected void ProfileCustomValidator_ServerValidate(object source, ServerValidateEventArgs args) { args.IsValid = !string.IsNullOrWhiteSpace(args.Value); }
        protected void SaveButton_Click(object sender, EventArgs e) { if (!Page.IsValid) return; const string sql = "UPDATE Customers SET FullName = @FullName, Phone = @Phone, Address = @Address WHERE CustomerID = @CustomerID"; using (SqlConnection connection = DbHelper.GetConnection()) using (SqlCommand command = DbHelper.CreateCommand(connection, sql, new SqlParameter("@FullName", NameTextBox.Text.Trim()), new SqlParameter("@Phone", PhoneTextBox.Text.Trim()), new SqlParameter("@Address", AddressTextBox.Text.Trim()), new SqlParameter("@CustomerID", CustomerId))) { connection.Open(); command.ExecuteNonQuery(); Session["CustomerName"] = NameTextBox.Text.Trim(); ShowMessage(MessageLabel, "Profile updated successfully.", true); } }
    }
}
