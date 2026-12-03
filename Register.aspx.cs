using System;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using SolarSync.Common;

namespace SolarSync
{
    public partial class Register : Page
    {
        protected void PasswordStrength_ServerValidate(object source, ServerValidateEventArgs args)
        {
            args.IsValid = !string.IsNullOrEmpty(args.Value) && args.Value.Length >= 8;
        }

        protected void RegisterButton_Click(object sender, EventArgs e)
        {
            Page.Validate("Register");
            if (!Page.IsValid)
            {
                return;
            }

            try
            {
                object existingUser = DbHelper.ExecuteScalar("SELECT UserId FROM Users WHERE Email = @Email", new SqlParameter("@Email", EmailTextBox.Text.Trim()));
                if (existingUser != null)
                {
                    StatusLabel.Text = "An account with this email already exists.";
                    StatusLabel.CssClass = "d-block mt-3 text-danger";
                    return;
                }

                string passwordHash = DbHelper.CreatePasswordHash(PasswordTextBox.Text);
                const string userSql = "INSERT INTO Users (FullName, Email, Phone, Address, PasswordHash, Role) VALUES (@FullName, @Email, @Phone, @Address, @PasswordHash, 'Customer'); SELECT CAST(SCOPE_IDENTITY() AS INT);";
                object userId = DbHelper.ExecuteScalar(userSql,
                    new SqlParameter("@FullName", FullNameTextBox.Text.Trim()),
                    new SqlParameter("@Email", EmailTextBox.Text.Trim()),
                    new SqlParameter("@Phone", PhoneTextBox.Text.Trim()),
                    new SqlParameter("@Address", AddressTextBox.Text.Trim()),
                    new SqlParameter("@PasswordHash", passwordHash));

                const string customerSql = "INSERT INTO Customers (UserId, FullName, Email, Phone, Address) VALUES (@UserId, @FullName, @Email, @Phone, @Address)";
                DbHelper.ExecuteNonQuery(customerSql,
                    new SqlParameter("@UserId", userId),
                    new SqlParameter("@FullName", FullNameTextBox.Text.Trim()),
                    new SqlParameter("@Email", EmailTextBox.Text.Trim()),
                    new SqlParameter("@Phone", PhoneTextBox.Text.Trim()),
                    new SqlParameter("@Address", AddressTextBox.Text.Trim()));

                StatusLabel.Text = "Registration complete. You can now log in.";
                StatusLabel.CssClass = "d-block mt-3 text-success";
            }
            catch (SqlException)
            {
                StatusLabel.Text = "Registration could not be completed. Please check the database and try again.";
                StatusLabel.CssClass = "d-block mt-3 text-danger";
            }
        }
    }
}
