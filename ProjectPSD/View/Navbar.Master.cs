using ProjectPSD.Controller;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProjectPSD.View
{
    public partial class Navbar : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["username"] == null)
            {
                Response.Redirect("Login.aspx");
            }

            string UserRole = UsersController.getUserByName(Session["username"].ToString()).UserRole;
            if(UserRole == "Admin")
            {
                if (Request.QueryString["Search"] != null)
                {
                    AdminSearchBarTextBox.Text = Request.QueryString["Search"];
                }
                adminNav.Style["Display"] = "block";
            }
            else
            {
                if (Request.QueryString["Search"] != null)
                {
                    CustomerSearchBarTextBox.Text = Request.QueryString["Search"];
                }
                customerNav.Style["Display"] = "block";
            }
        }

        protected void LogoutButton_Click(object sender, EventArgs e)
        {
            Session["username"] = null;
            Response.Redirect("Login.aspx");
        }

        protected void SearchBarAdminButton_Click(object sender, EventArgs e)
        {
            string search = AdminSearchBarTextBox.Text;
            Response.Redirect("ManageCard.aspx?Search=" + search);
        }

        protected void CustomerSearchBarButton_Click(object sender, EventArgs e)
        {
            string search = CustomerSearchBarTextBox.Text;
            Response.Redirect("OrderCard.aspx?Search=" + search);
        }
    }
}