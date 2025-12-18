using ProjectPSD.Controller;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProjectPSD.View
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void LoginButton_Click(object sender, EventArgs e)
        {
            string UserName = UsernameTextBox.Text;
            string Password = PasswordTextBox.Text;

            string errMsg = UsersController.validateUser(UserName, Password);
            if (errMsg == "")
            {
                Session["username"] = UserName;
                Response.Redirect("Home.aspx");
            }
            else
            {
                ErrorLabel.Text = errMsg;
            }
        }
    }
}