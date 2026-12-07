using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using SolarSync.Common;

namespace SolarSync
{
    public partial class AdminContactEnquiries : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                BindEnquiries(string.Empty);
        }

        protected void SearchButton_Click(object sender, EventArgs e)
        {
            string search = SearchTextBox.Text.Trim();
            if (search.Length > 300)
            {
                ShowMessage("Search text is too long.", false);
                return;
            }

            BindEnquiries(search);
        }

        protected void ClearButton_Click(object sender, EventArgs e)
        {
            SearchTextBox.Text = string.Empty;
            BindEnquiries(string.Empty);
        }

        private void BindEnquiries(string search)
        {
            const string sql = @"SELECT EnquiryId, FullName, Email, Phone, Message, CreatedDate
                                 FROM ContactEnquiries
                                 WHERE @Search = N''
                                    OR FullName LIKE N'%' + @Search + N'%'
                                    OR Email LIKE N'%' + @Search + N'%'
                                    OR Phone LIKE N'%' + @Search + N'%'
                                    OR Message LIKE N'%' + @Search + N'%'
                                 ORDER BY CreatedDate DESC, EnquiryId DESC";
            try
            {
                DataTable enquiries = DbHelper.ExecuteTable(sql,
                    new SqlParameter("@Search", SqlDbType.NVarChar, 300) { Value = search });
                EnquiriesGrid.DataSource = enquiries;
                EnquiriesGrid.DataBind();
                ShowMessage(enquiries.Rows.Count == 0 ? "No contact enquiries match this search." : string.Empty, true);
            }
            catch (SqlException)
            {
                ShowMessage("Contact enquiries could not be loaded. Please try again.", false);
            }
        }

        private void ShowMessage(string message, bool success)
        {
            MessageLabel.Text = message;
            MessageLabel.CssClass = success ? "d-block mb-3 text-muted" : "alert alert-danger d-block mb-3";
        }
    }
}
