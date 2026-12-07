using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SolarSync
{
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void DownloadButton_Click(object sender, EventArgs e)
        {
            string filePath = Server.MapPath("~/Documents/SolarSync-Brochure.pdf");
            if (!File.Exists(filePath))
            {
                BrochureStatusLabel.Text = "The brochure PDF is not currently available.";
                return;
            }

            Response.Clear();
            Response.ContentType = "application/pdf";
            Response.AddHeader("Content-Disposition", "attachment; filename=SolarSync-Brochure.pdf");
            Response.TransmitFile(filePath);
            Response.End();
        }
    }
}