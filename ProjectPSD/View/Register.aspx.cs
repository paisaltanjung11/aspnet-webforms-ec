using ProjectPSD.Controller;
using ProjectPSD.Handler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProjectPSD.View
{
    public partial class Register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void RegisterButton_Click(object sender, EventArgs e)
        {
            string UserName = UsernameTextBox.Text;
            string UserEmail = UseremailTextBox.Text;
            string Password = PasswordTextBox.Text;
            string ConfirmPassword = ConfirmPasswordTextBox.Text;
            bool isMale = MaleRadioButton.Checked;
            DateTime UserDOB = DOBCalendar.SelectedDate;
            string UserRole = "Customer";

            string errorMsg = UsersController.insertUser(UserName, UserEmail, Password, ConfirmPassword, isMale, UserDOB, UserRole);
            if (errorMsg == "")
            {
                Response.Redirect("Login.aspx");
            }
            else
            {
                ErrorLabel.Text = errorMsg;
                return;
            }
        }
    }
}