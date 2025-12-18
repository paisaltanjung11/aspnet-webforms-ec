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
    public partial class EditCard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString["CardID"] == null)
            {
                Response.Redirect("ManageCard.aspx");
            }
            if (!IsPostBack)
            {
                FillTextBox();
            }
        }

        protected void FillTextBox()
        {
            int CardID = int.Parse(Request.QueryString["CardID"]);
            Card card = CardController.getCardByID(CardID);
            CardNameTextBox.Text = card.CardName;
            CardPriceTextBox.Text = card.CardPrice.ToString();
            CardDescriptionTextBox.Text = card.CardDesc;
            if(card.CardType == "Spell")
            {
                SpellRadioButton.Checked = true;
            }
            else
            {
                SpellRadioButton.Checked= false;
                MonsterRadioButton.Checked = true;
            }

            if (card.isFoil[0] == 1)
            {
                YesRadioButton.Checked = true;
            }
            else
            {
                YesRadioButton.Checked= false;
                NoRadioButton.Checked = true;
            }
        }

        protected void EditCardButton_Click(object sender, EventArgs e)
        {
            int CardID = int.Parse(Request.QueryString["CardID"]);
            string CardName = CardNameTextBox.Text;
            int CardPrice = int.Parse(CardPriceTextBox.Text);
            string CardDesc = CardDescriptionTextBox.Text;
            bool isSpell = SpellRadioButton.Checked;
            bool isFoil = YesRadioButton.Checked;

            string errMessage = CardController.updateCard(CardID, CardName, CardPrice, CardDesc, isSpell, isFoil);

            if(errMessage == "")
            {
                Response.Redirect("ManageCard.aspx");
            }
            else
            {
                ErrLabel.Text = errMessage;
            }
        }
    }
}