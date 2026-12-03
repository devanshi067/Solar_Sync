using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace SolarSync.Common
{
    public class CustomerPage : Page
    {
        protected int UserId { get; private set; }
        protected int CustomerId { get; private set; }
        protected string CustomerName { get; private set; }

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);

            if (Session["UserID"] == null || Session["CustomerID"] == null ||
                !string.Equals(Convert.ToString(Session["Role"]), "Customer", StringComparison.OrdinalIgnoreCase))
            {
                Response.Redirect("~/Public/Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            UserId = Convert.ToInt32(Session["UserID"]);
            CustomerId = Convert.ToInt32(Session["CustomerID"]);
            CustomerName = Convert.ToString(Session["CustomerName"]);
        }

        protected bool IsOwnedProject(int projectId)
        {
            const string sql = "SELECT COUNT(1) FROM Projects WHERE ProjectID = @ProjectID AND CustomerID = @CustomerID";
            using (SqlConnection connection = DbHelper.GetConnection())
            using (SqlCommand command = DbHelper.CreateCommand(connection, sql,
                new SqlParameter("@ProjectID", SqlDbType.Int) { Value = projectId },
                new SqlParameter("@CustomerID", SqlDbType.Int) { Value = CustomerId }))
            {
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
        }

        protected void ShowMessage(System.Web.UI.WebControls.Label label, string message, bool success)
        {
            label.Text = message;
            label.CssClass = success ? "alert alert-success d-block" : "alert alert-danger d-block";
        }

        protected void Logout()
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Public/Login.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
