using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using SolarSync.Common;

namespace SolarSync
{
    public partial class AdminNotifications : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindCustomers();
                BindNotifications();
            }
        }

        protected void SendButton_Click(object sender, EventArgs e)
        {
            Page.Validate("Notification");
            string message = NotificationMessageTextBox.Text.Trim();
            int customerId;
            if (!Page.IsValid || message.Length == 0 || message.Length > 2000 ||
                !int.TryParse(CustomerDropDown.SelectedValue, out customerId) || customerId <= 0)
            {
                ShowMessage("Select a customer and enter a message of up to 2,000 characters.", false);
                return;
            }

            const string sql = @"INSERT INTO Notifications (CustomerID, Message)
                                 SELECT CustomerID, @Message
                                 FROM Customers
                                 WHERE CustomerID = @CustomerID";
            try
            {
                int affected = DbHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@CustomerID", SqlDbType.Int) { Value = customerId },
                    new SqlParameter("@Message", SqlDbType.NVarChar, 2000) { Value = message });
                if (affected != 1)
                {
                    ShowMessage("The selected customer was not found. No notification was created.", false);
                    return;
                }
            }
            catch (SqlException)
            {
                ShowMessage("The notification could not be created. Please try again.", false);
                return;
            }

            NotificationMessageTextBox.Text = string.Empty;
            ShowMessage("Notification created successfully.", true);
            BindNotifications();
        }

        private void BindCustomers()
        {
            try
            {
                DataTable customers = DbHelper.ExecuteTable(
                    "SELECT CustomerID, FullName, Email FROM Customers ORDER BY FullName, CustomerID");
                CustomerDropDown.DataSource = customers;
                CustomerDropDown.DataTextField = "FullName";
                CustomerDropDown.DataValueField = "CustomerID";
                CustomerDropDown.DataBind();
                CustomerDropDown.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select customer --", string.Empty));
                SendButton.Enabled = customers.Rows.Count > 0;
                if (customers.Rows.Count == 0)
                    ShowMessage("There are no customers to notify.", true);
            }
            catch (SqlException)
            {
                SendButton.Enabled = false;
                ShowMessage("Customers could not be loaded. Please try again.", false);
            }
        }

        private void BindNotifications()
        {
            try
            {
                NotificationsGrid.DataSource = DbHelper.ExecuteTable(
                    @"SELECT TOP 100 c.FullName AS CustomerName, n.Message,
                             CASE WHEN n.IsRead = 1 THEN N'Read' ELSE N'Unread' END AS ReadStatus,
                             n.CreatedDate
                      FROM Notifications n
                      INNER JOIN Customers c ON c.CustomerID = n.CustomerID
                      ORDER BY n.CreatedDate DESC, n.NotificationID DESC");
                NotificationsGrid.DataBind();
            }
            catch (SqlException)
            {
                ShowMessage("Notifications could not be loaded. Please try again.", false);
            }
        }

        private void ShowMessage(string message, bool success)
        {
            MessageLabel.Text = message;
            MessageLabel.CssClass = success ? "d-block mb-3 text-success" : "alert alert-danger d-block mb-3";
        }
    }
}
