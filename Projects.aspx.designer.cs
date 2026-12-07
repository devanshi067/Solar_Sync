namespace SolarSync
{
    public partial class AdminProjects
    {
        protected global::System.Web.UI.WebControls.Label MessageLabel;
        protected global::System.Web.UI.WebControls.Panel AddProjectPanel;
        protected global::System.Web.UI.WebControls.ValidationSummary AddProjectSummary;
        protected global::System.Web.UI.WebControls.DropDownList CustomerDropDown;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator CustomerRequired;
        protected global::System.Web.UI.WebControls.TextBox ProjectNameTextBox;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator ProjectNameRequired;
        protected global::System.Web.UI.WebControls.TextBox LocationTextBox;
        protected global::System.Web.UI.WebControls.TextBox SystemCapacityTextBox;
        protected global::System.Web.UI.WebControls.RegularExpressionValidator SystemCapacityFormat;
        protected global::System.Web.UI.WebControls.TextBox InstallationDateTextBox;
        protected global::System.Web.UI.WebControls.Button AddProjectButton;
        protected global::System.Web.UI.WebControls.TextBox SearchTextBox;
        protected global::System.Web.UI.WebControls.DropDownList StatusFilterDropDown;
        protected global::System.Web.UI.WebControls.Button SearchButton;
        protected global::System.Web.UI.WebControls.Button ClearButton;
        protected global::System.Web.UI.WebControls.GridView ProjectsGrid;
        protected global::System.Web.UI.WebControls.Panel ProjectDetailsPanel;
        protected global::System.Web.UI.WebControls.Label DetailProjectNameLabel;
        protected global::System.Web.UI.WebControls.Label DetailCustomerLabel;
        protected global::System.Web.UI.WebControls.Label DetailLocationLabel;
        protected global::System.Web.UI.WebControls.Label DetailCapacityLabel;
        protected global::System.Web.UI.WebControls.Label DetailCreatedLabel;
        protected global::System.Web.UI.WebControls.Label DetailInstallationDateLabel;
        protected global::System.Web.UI.WebControls.Label DetailTechnicianLabel;
        protected global::System.Web.UI.WebControls.Label DetailInstallationLabel;
        protected global::System.Web.UI.WebControls.Label DetailProgressLabel;
        protected global::System.Web.UI.WebControls.TextBox StatusTextBox;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator StatusRequired;
        protected global::System.Web.UI.WebControls.Button SaveStatusButton;
    }
}
