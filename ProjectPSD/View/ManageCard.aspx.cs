using ProjectPSD.Controller;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProjectPSD.View
{
    public partial class ManageCard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            LoadGrid();
        }

        private void LoadGrid()
        {
            string search = Request.QueryString["Search"];

            if (search == null)
            {
                ManageCardGridView.DataSource = CardController.getCards();
                ManageCardGridView.DataBind();
            }
            else
            {
                ManageCardGridView.DataSource = CardController.searchCardsByName(search);
                ManageCardGridView.DataBind();
            }
        }

        protected void DeleteButton_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            GridViewRow row = (GridViewRow)button.NamingContainer;

            int cardID = int.Parse(row.Cells[0].Text);

            CardController.deleteCard(cardID);

            LoadGrid();
        }

        protected void UpdateButton_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            GridViewRow row = (GridViewRow)button.NamingContainer;

            int cardID = int.Parse(row.Cells[0].Text);

            Response.Redirect("EditCard.aspx?CardID=" + cardID);
        }

        protected void InsertCardButton_Click(object sender, EventArgs e)
        {
            Response.Redirect("AddCard.aspx");
        }
    }
}