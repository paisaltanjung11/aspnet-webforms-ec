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
    public partial class CardDetail : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString["CardID"] == null)
            {
                Response.Redirect("OrderCard.aspx");
            }
            if (!IsPostBack)
            {
                LoadDetail();
            }
        }

        public void LoadDetail()
        {
            int CardID = int.Parse(Request.QueryString["CardID"]);

            Card card = CardController.getCardByID(CardID);

            CardIDCell.Text = card.CardID.ToString();
            CardNameCell.Text = card.CardName;
            CardPriceCell.Text = card.CardPrice.ToString();
            CardTypeCell.Text = card.CardType;
            CardDescriptionCell.Text = card.CardDesc;

            return;
        }

        protected void BackButton_Click(object sender, EventArgs e)
        {
            Response.Redirect("OrderCard.aspx");
        }
    }
}