using System;
using System.Web.UI;

namespace SolarSync
{
    public partial class AdminMaster : MasterPage
    {
        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);

            int userId;
            if (!int.TryParse(Convert.ToString(Session["UserID"]), out userId) || userId <= 0 ||
                !string.Equals(Convert.ToString(Session["Role"]), "Admin", StringComparison.OrdinalIgnoreCase))
            {
                Response.Redirect("~/Public/Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
        }

        protected void LogoutButton_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Public/Login.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
