using System;
using System.Data.SqlClient;
using System.Web.UI;
using SolarSync.Common;

namespace SolarSync
{
    public partial class Contact : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && !string.IsNullOrWhiteSpace(Request.QueryString["service"]))
            {
                MessageTextBox.Text = "I would like to enquire about " + Request.QueryString["service"] + " services.";
            }
        }

        protected void SubmitButton_Click(object sender, EventArgs e)
        {
            Page.Validate("Contact");
            if (!Page.IsValid)
            {
                return;
            }

            try
            {
                const string sql = "INSERT INTO ContactEnquiries (FullName, Email, Phone, Message) VALUES (@FullName, @Email, @Phone, @Message)";
                DbHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@FullName", FullNameTextBox.Text.Trim()),
                    new SqlParameter("@Email", EmailTextBox.Text.Trim()),
                    new SqlParameter("@Phone", PhoneTextBox.Text.Trim()),
                    new SqlParameter("@Message", MessageTextBox.Text.Trim()));

                StatusLabel.Text = "Thank you. Your enquiry has been sent successfully.";
                StatusLabel.CssClass = "d-block mt-3 text-success";
                FullNameTextBox.Text = string.Empty;
                EmailTextBox.Text = string.Empty;
                PhoneTextBox.Text = string.Empty;
                MessageTextBox.Text = string.Empty;
            }
            catch (SqlException)
            {
                StatusLabel.Text = "We could not save your enquiry right now. Please try again later.";
                StatusLabel.CssClass = "d-block mt-3 text-danger";
            }
        }
    }
}