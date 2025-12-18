using ProjectPSD.Controller;
using ProjectPSD.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProjectPSD.View
{
    public partial class Profile : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["username"] == null)
            {
                Response.Redirect("Login.aspx");
            }
            if (!IsPostBack)
            {
                LoadDetail();
            }
        }

        protected void LoadDetail()
        {
            string UserName = Session["username"] as string;

            User user = UsersController.getUserByName(UserName);

            UserIDCell.Text = user.UserID.ToString();
            UserNameCell.Text = user.UserName;
            UserEmailCell.Text = user.UserEmail;
            UserGenderCell.Text = user.UserGender;

            return;
        }

        protected void EditButton_Click(object sender, EventArgs e)
        {
            if (EditSection.Style["display"] == "none")
            {
                User user = UsersController.getUserByName(Session["username"] as string);
                UsernameTextBox.Text = user.UserName;
                UseremailTextBox.Text = user.UserEmail;
                if(user.UserGender == "Male")
                {
                    MaleRadioButton.Checked = true;
                }
                else
                {
                    FemaleRadioButton.Checked = true;
                }

                EditSection.Style["display"] = "block";
                EditButton.Text = "Confirm Edit";
            }
            else
            {
                string UserName = UsernameTextBox.Text;
                int UserID = UsersController.getUserByName(Session["username"] as string).UserID;
                string UserEmail = UseremailTextBox.Text;
                bool isMale = MaleRadioButton.Checked;

                string errLabel = UsersController.updateUsersProfile(UserID, UserName, UserEmail, isMale);

                if(errLabel == "")
                {
                    Session["username"] = UserName;
                    LoadDetail();

                    EditSection.Style["display"] = "none";
                    EditButton.Text = "Edit";
                }
                else
                {
                    ProfileErrorLabel.Text = errLabel;
                }
            }
        }

        protected void ChangePasswordButton_Click(object sender, EventArgs e)
        {
            if (ChangePasswordSection.Style["display"] == "none")
            {
                ChangePasswordSection.Style["display"] = "block";
                ChangePasswordButton.Text = "Confirm Change Password";
            }
            else
            {
                int UserID = UsersController.getUserByName(Session["username"] as string).UserID;
                string oldPassword = OldPasswordLabel.Text;
                string newPassword = NewPasswordLabel.Text;
                string confirmPassword = ConfirmPasswordLabel.Text;

                string errPasswordLabel = UsersController.updateUsersPassword(UserID, oldPassword, newPassword, confirmPassword);

                if(errPasswordLabel == "")
                {
                    ChangePasswordSection.Style["display"] = "none";
                    ChangePasswordButton.Text = "Change Password";
                }
                else
                {
                    ErrPasswordLabel.Text = errPasswordLabel;
                }
            }
        }
    }
}