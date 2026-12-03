using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using SolarSync.Common;

namespace SolarSync
{
    public partial class Login : Page
    {
        protected void LoginButton_Click(object sender, EventArgs e)
        {
            Page.Validate("Login");
            if (!Page.IsValid)
            {
                return;
            }

            try
            {
                DataTable users = DbHelper.ExecuteTable("SELECT TOP 1 UserId, FullName, PasswordHash, Role FROM Users WHERE Email = @Email", new SqlParameter("@Email", EmailTextBox.Text.Trim()));
                if (users.Rows.Count == 0 || !DbHelper.VerifyPassword(PasswordTextBox.Text, Convert.ToString(users.Rows[0]["PasswordHash"])))
                {
                    ShowError("Invalid email or password.");
                    return;
                }

                DataRow user = users.Rows[0];
                string role = Convert.ToString(user["Role"]);
                Session["UserId"] = user["UserId"];
                Session["FullName"] = Convert.ToString(user["FullName"]);
                Session["Role"] = role;

                if (string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
                {
                    Response.Redirect("~/Admin/Dashboard.aspx", false);
                }
                else if (string.Equals(role, "Project Manager", StringComparison.OrdinalIgnoreCase) || string.Equals(role, "ProjectManager", StringComparison.OrdinalIgnoreCase))
                {
                    Response.Redirect("~/ProjectManager/Dashboard.aspx", false);
                }
                else
                {
                    Response.Redirect("~/Customer/Dashboard.aspx", false);
                }
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (SqlException)
            {
                ShowError("Login is temporarily unavailable. Please try again later.");
            }
        }

        private void ShowError(string message)
        {
            StatusLabel.Text = message;
            StatusLabel.CssClass = "d-block mt-3 text-danger";
        }
    }
}
