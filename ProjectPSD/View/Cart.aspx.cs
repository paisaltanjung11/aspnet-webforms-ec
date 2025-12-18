using ProjectPSD.Controller;
using ProjectPSD.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProjectPSD.View
{
    public partial class Cart : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["username"] == null)
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                LoadGrid();
            }
        }

        protected void LoadGrid()
        {
            string userName = Session["username"] as string;
            int UserID = UsersController.getUserByName(userName).UserID;
            CartGridView.DataSource = CartController.getUsersCarts(UserID);
            CartGridView.DataBind();
        }

        protected void IncreaseButton_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            GridViewRow row = (GridViewRow)button.NamingContainer;

            string userName = Session["username"] as string;
            int cardID = int.Parse(row.Cells[1].Text);
            int UserID = UsersController.getUserByName(userName).UserID;

            CartController.increaseQuantity(cardID, UserID);
            LoadGrid();
        }

        protected void DecreaseButton_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            GridViewRow row = (GridViewRow)button.NamingContainer;

            string userName = Session["username"] as string;
            int cardID = int.Parse(row.Cells[1].Text);
            int UserID = UsersController.getUserByName(userName).UserID;

            CartController.decreaseQuantity(cardID, UserID);
            LoadGrid();
        }

        protected void CheckOutButton_Click(object sender, EventArgs e)
        {
            Response.Redirect("CheckOut.aspx");
        }

        protected void ClearCartButton_Click(object sender, EventArgs e)
        {
            string userName = Session["username"] as string;
            int UserID = UsersController.getUserByName(userName).UserID;
            CartController.clearUsersCarts(UserID);

            LoadGrid();
        }
    }
}