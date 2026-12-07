using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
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
                return;

            string selectedRole = AccountTypeDropDown.SelectedValue;
            if (!string.Equals(selectedRole, "Customer", StringComparison.Ordinal) &&
                !string.Equals(selectedRole, "Admin", StringComparison.Ordinal))
            {
                ShowStatus("Select a valid account type.", false);
                return;
            }

            string fullName = FullNameTextBox.Text.Trim();
            string email = EmailTextBox.Text.Trim();
            string phone = PhoneTextBox.Text.Trim();
            string address = AddressTextBox.Text.Trim();
            string password = PasswordTextBox.Text;
            if (fullName.Length < 2 || fullName.Length > 120 ||
                email.Length > 150 || !Regex.IsMatch(email, @"^[^\s@]+@[^\s@]+\.[^\s@]+$") ||
                phone.Length > 30 || (!string.IsNullOrEmpty(phone) && !Regex.IsMatch(phone, @"^[0-9+()\-\s]{7,30}$")) ||
                address.Length > 300 || password.Length < 8 || password.Length > 128 ||
                !string.Equals(password, ConfirmPasswordTextBox.Text, StringComparison.Ordinal))
            {
                ShowStatus("Check the name, email, optional phone and address lengths, and password requirements.", false);
                return;
            }

            string emailForStorage = email;
            string passwordHash = DbHelper.CreatePasswordHash(password);

            try
            {
                using (SqlConnection connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        const string existsSql = "SELECT COUNT(1) FROM Users WITH (UPDLOCK, HOLDLOCK) WHERE Email = @Email";
                        using (SqlCommand command = DbHelper.CreateCommand(connection, existsSql,
                            new SqlParameter("@Email", SqlDbType.NVarChar, 150) { Value = emailForStorage }))
                        {
                            command.Transaction = transaction;
                            if (Convert.ToInt32(command.ExecuteScalar()) > 0)
                            {
                                transaction.Rollback();
                                ShowStatus("An account with this email already exists.", false);
                                return;
                            }
                        }

                        const string userSql = @"INSERT INTO Users (FullName, Email, Phone, Address, PasswordHash, Role)
                                                 VALUES (@FullName, @Email, @Phone, @Address, @PasswordHash, @Role);
                                                 SELECT CAST(SCOPE_IDENTITY() AS INT);";
                        int userId;
                        using (SqlCommand command = DbHelper.CreateCommand(connection, userSql,
                            new SqlParameter("@FullName", SqlDbType.NVarChar, 120) { Value = fullName },
                            new SqlParameter("@Email", SqlDbType.NVarChar, 150) { Value = emailForStorage },
                            new SqlParameter("@Phone", SqlDbType.NVarChar, 30) { Value = phone },
                            new SqlParameter("@Address", SqlDbType.NVarChar, 300) { Value = address },
                            new SqlParameter("@PasswordHash", SqlDbType.NVarChar, 500) { Value = passwordHash },
                            new SqlParameter("@Role", SqlDbType.NVarChar, 40) { Value = selectedRole }))
                        {
                            command.Transaction = transaction;
                            userId = Convert.ToInt32(command.ExecuteScalar());
                        }

                        if (string.Equals(selectedRole, "Customer", StringComparison.Ordinal))
                        {
                            const string customerSql = @"INSERT INTO Customers (UserId, FullName, Email, Phone, Address)
                                                         VALUES (@UserId, @FullName, @Email, @Phone, @Address)";
                            using (SqlCommand command = DbHelper.CreateCommand(connection, customerSql,
                                new SqlParameter("@UserId", SqlDbType.Int) { Value = userId },
                                new SqlParameter("@FullName", SqlDbType.NVarChar, 120) { Value = fullName },
                                new SqlParameter("@Email", SqlDbType.NVarChar, 150) { Value = emailForStorage },
                                new SqlParameter("@Phone", SqlDbType.NVarChar, 30) { Value = phone },
                                new SqlParameter("@Address", SqlDbType.NVarChar, 300) { Value = address }))
                            {
                                command.Transaction = transaction;
                                command.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                    }
                }

                Response.Redirect("~/Public/Login.aspx?registered=1", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                    ShowStatus("An account with this email already exists.", false);
                else
                    ShowStatus("Registration could not be completed because of a database error. Please try again.", false);
            }
        }

        private void ShowStatus(string message, bool success)
        {
            StatusLabel.Text = message;
            StatusLabel.CssClass = success ? "d-block mt-3 text-success" : "d-block mt-3 text-danger";
        }
    }
}
