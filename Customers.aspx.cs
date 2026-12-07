using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using SolarSync.Common;

namespace SolarSync
{
    public partial class AdminCustomers : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                BindCustomers(string.Empty);
        }

        protected void SearchButton_Click(object sender, EventArgs e)
        {
            string search = SearchTextBox.Text.Trim();
            if (search.Length > 150)
            {
                ShowMessage("Search text is too long.", false);
                return;
            }

            CustomerDetailsPanel.Visible = false;
            BindCustomers(search);
        }

        protected void ClearButton_Click(object sender, EventArgs e)
        {
            SearchTextBox.Text = string.Empty;
            CustomerDetailsPanel.Visible = false;
            ShowMessage(string.Empty, true);
            BindCustomers(string.Empty);
        }

        protected void CustomersGrid_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "ViewCustomer")
                return;

            int customerId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out customerId) || customerId <= 0)
            {
                ShowMessage("Select a valid customer.", false);
                return;
            }

            LoadCustomerDetails(customerId);
        }

        private void BindCustomers(string search)
        {
            const string sql = @"SELECT CustomerID, FullName, Email, Phone, CreatedDate
                                 FROM Customers
                                 WHERE @Search = N''
                                    OR FullName LIKE N'%' + @Search + N'%'
                                    OR Email LIKE N'%' + @Search + N'%'
                                    OR Phone LIKE N'%' + @Search + N'%'
                                 ORDER BY FullName, CustomerID";
            try
            {
                DataTable customers = DbHelper.ExecuteTable(sql,
                    new SqlParameter("@Search", SqlDbType.NVarChar, 150) { Value = search });
                CustomersGrid.DataSource = customers;
                CustomersGrid.DataBind();
                if (customers.Rows.Count == 0)
                    ShowMessage("No customers match your search.", true);
                else
                    ShowMessage(string.Empty, true);
            }
            catch (SqlException)
            {
                ShowMessage("Customer information could not be loaded. Please try again.", false);
            }
        }

        private void LoadCustomerDetails(int customerId)
        {
            const string customerSql = @"SELECT FullName, Email, Phone, Address
                                         FROM Customers
                                         WHERE CustomerID = @CustomerID";
            const string projectsSql = @"SELECT ProjectName, Location, Status, CreatedDate
                                         FROM Projects
                                         WHERE CustomerID = @CustomerID
                                         ORDER BY CreatedDate DESC";
            try
            {
                DataTable customer = DbHelper.ExecuteTable(customerSql,
                    new SqlParameter("@CustomerID", SqlDbType.Int) { Value = customerId });
                if (customer.Rows.Count != 1)
                {
                    CustomerDetailsPanel.Visible = false;
                    ShowMessage("Customer not found.", false);
                    return;
                }

                DataRow row = customer.Rows[0];
                DetailNameLabel.Text = Server.HtmlEncode(Convert.ToString(row["FullName"]));
                DetailEmailLabel.Text = Server.HtmlEncode(Convert.ToString(row["Email"]));
                DetailPhoneLabel.Text = row["Phone"] == DBNull.Value ? "Not provided" : Server.HtmlEncode(Convert.ToString(row["Phone"]));
                DetailAddressLabel.Text = row["Address"] == DBNull.Value ? "Not provided" : Server.HtmlEncode(Convert.ToString(row["Address"]));

                DataTable projects = DbHelper.ExecuteTable(projectsSql,
                    new SqlParameter("@CustomerID", SqlDbType.Int) { Value = customerId });
                CustomerProjectsGrid.DataSource = projects;
                CustomerProjectsGrid.DataBind();
                CustomerDetailsPanel.Visible = true;
                ShowMessage(string.Empty, true);
            }
            catch (SqlException)
            {
                CustomerDetailsPanel.Visible = false;
                ShowMessage("Customer details could not be loaded. Please try again.", false);
            }
        }

        private void ShowMessage(string message, bool success)
        {
            MessageLabel.Text = message;
            MessageLabel.CssClass = success ? "d-block mb-3 text-muted" : "alert alert-danger d-block mb-3";
        }
    }
}
