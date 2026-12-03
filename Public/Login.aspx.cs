using System;
using System.Data;
using System.Data.SqlClient;
using SolarSync.Common;

namespace SolarSync.Public
{
    public partial class Login : System.Web.UI.Page
    {
        protected void LoginButton_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            const string sql = "SELECT u.UserID, u.Role, c.CustomerID, c.FullName FROM Users u INNER JOIN Customers c ON c.UserID = u.UserID WHERE u.Email = @Email AND u.Password = @Password AND u.Role = 'Customer'";
            using (SqlConnection connection = DbHelper.GetConnection())
            using (SqlCommand command = DbHelper.CreateCommand(connection, sql,
                new SqlParameter("@Email", SqlDbType.NVarChar, 150) { Value = EmailTextBox.Text.Trim() },
                new SqlParameter("@Password", SqlDbType.NVarChar, 200) { Value = PasswordTextBox.Text }))
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        Session["UserID"] = reader["UserID"];
                        Session["CustomerID"] = reader["CustomerID"];
                        Session["Role"] = reader["Role"];
                        Session["CustomerName"] = reader["FullName"];
                        Response.Redirect("~/Dashboard.aspx");
                        return;
                    }
                }
            }

            MessageLabel.Text = "Invalid customer email or password.";
            MessageLabel.CssClass = "alert alert-danger d-block";
        }
    }
}
