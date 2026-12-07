
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using SolarSync.Common;

namespace SolarSync
{
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && string.Equals(Request.QueryString["registered"], "1", StringComparison.Ordinal))
            {
                StatusLabel.Text = "Registration complete. You can now log in.";
                StatusLabel.CssClass = "d-block mt-3 text-success";
            }
        }

        protected void LoginButton_Click(object sender, EventArgs e)
        {
            Page.Validate("Login");

            if (!Page.IsValid)
                return;

            string selectedRole = AccountTypeDropDown.SelectedValue;
            if (!string.Equals(selectedRole, "Customer", StringComparison.Ordinal) &&
                !string.Equals(selectedRole, "Admin", StringComparison.Ordinal))
            {
                ShowError("Select a valid account type.");
                return;
            }

            try
            {
                DataTable users = DbHelper.ExecuteTable(
                    @"SELECT TOP 1 UserId, FullName, PasswordHash, Role
                      FROM Users
                      WHERE Email = @Email AND Role = @Role",
                    new SqlParameter("@Email", SqlDbType.NVarChar, 150)
                    {
                        Value = EmailTextBox.Text.Trim()
                    },
                    new SqlParameter("@Role", SqlDbType.NVarChar, 40)
                    {
                        Value = selectedRole
                    });

                if (users.Rows.Count == 0)
                {
                    ShowError("Email, password, or account type is incorrect.");
                    return;
                }

                DataRow user = users.Rows[0];

                if (!DbHelper.VerifyPassword(
                    PasswordTextBox.Text,
                    Convert.ToString(user["PasswordHash"])))
                {
                    ShowError("Email, password, or account type is incorrect.");
                    return;
                }

                string role = Convert.ToString(user["Role"]);
                int userId = Convert.ToInt32(user["UserId"]);

                Session.Clear();
                Session["UserID"] = userId;
                Session["FullName"] = Convert.ToString(user["FullName"]);
                Session["Role"] = role;

                if (string.Equals(role, "Customer",
                    StringComparison.OrdinalIgnoreCase))
                {
                    object customerId = DbHelper.ExecuteScalar(
                        @"SELECT CustomerID
                          FROM Customers
                          WHERE UserID = @UserID",
                        new SqlParameter("@UserID", userId));

                    if (customerId == null ||
                        customerId == DBNull.Value)
                    {
                        Session.Clear();
                        ShowError("Customer account details were not found.");
                        return;
                    }

                    Session["CustomerID"] = customerId;
                    Session["CustomerName"] =
                        Convert.ToString(user["FullName"]);

                    Response.Redirect("~/Customer/Dashboard.aspx", false);
                }
                else if (string.Equals(role, "Admin",
                    StringComparison.OrdinalIgnoreCase))
                {
                    Session["AdminName"] = Convert.ToString(user["FullName"]);
                    Response.Redirect("~/Admin/Dashboard.aspx", false);
                }
                else
                {
                    Session.Clear();
                    ShowError("Your account role is not recognized.");
                    return;
                }

                Context.ApplicationInstance.CompleteRequest();
            }
            catch (SqlException)
            {
                ShowError("Login is temporarily unavailable. Please try again.");
            }
        }

        private void ShowError(string message)
        {
            StatusLabel.Text = message;
            StatusLabel.CssClass = "d-block mt-3 text-danger";
        }
    }
}
