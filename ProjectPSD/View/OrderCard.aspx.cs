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
    public partial class OrderCard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadGrid();
            }
        }

        private void LoadGrid()
        {
            string search = Request.QueryString["Search"];

            if (search == null)
            {
                OrderCardGridView.DataSource = CardController.getCards();
                OrderCardGridView.DataBind();
            }
            else
            {
                OrderCardGridView.DataSource = CardController.searchCardsByName(search);
                OrderCardGridView.DataBind();
            }
        }

        protected void DetailButton_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            GridViewRow row = (GridViewRow)button.NamingContainer;

            int cardID = int.Parse(row.Cells[0].Text);

            Response.Redirect("CardDetail.aspx?CardID=" + cardID);
        }

        protected void AddToCartButton_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            GridViewRow row = (GridViewRow)button.NamingContainer;

            int cardID = int.Parse(row.Cells[0].Text);

            string userName = Session["username"] as string;
            User user = UsersController.getUserByName(userName);
            int userID = user.UserID;

            CartController.insertCart(cardID, userID, 1);
        }
    }
}