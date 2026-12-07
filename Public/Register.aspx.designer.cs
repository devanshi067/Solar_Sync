namespace SolarSync
{
    public partial class Register
    {
        protected global::System.Web.UI.WebControls.ValidationSummary RegisterSummary;
        protected global::System.Web.UI.WebControls.DropDownList AccountTypeDropDown;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator AccountTypeRequired;
        protected global::System.Web.UI.WebControls.TextBox FullNameTextBox;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator FullNameRequired;
        protected global::System.Web.UI.WebControls.TextBox EmailTextBox;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator EmailRequired;
        protected global::System.Web.UI.WebControls.RegularExpressionValidator EmailFormat;
        protected global::System.Web.UI.WebControls.TextBox PhoneTextBox;
        protected global::System.Web.UI.WebControls.RegularExpressionValidator PhoneFormat;
        protected global::System.Web.UI.WebControls.TextBox AddressTextBox;
        protected global::System.Web.UI.WebControls.TextBox PasswordTextBox;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator PasswordRequired;
        protected global::System.Web.UI.WebControls.CustomValidator PasswordStrength;
        protected global::System.Web.UI.WebControls.TextBox ConfirmPasswordTextBox;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator ConfirmRequired;
        protected global::System.Web.UI.WebControls.CompareValidator PasswordCompare;
        protected global::System.Web.UI.WebControls.Button RegisterButton;
        protected global::System.Web.UI.WebControls.Label StatusLabel;
    }
}
