using ProjectPSD.Controller;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProjectPSD.View
{
    public partial class AddCard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void AddCardutton_Click(object sender, EventArgs e)
        {
            string CardName = CardNameTextBox.Text;
            int CardPrice = int.Parse(CardPriceTextBox.Text);
            string CardDesc = CardDescriptionTextBox.Text;
            bool isSpell = SpellRadioButton.Checked;
            bool isFoil = YesRadioButton.Checked;

            string errMessage = CardController.insertCard(CardName, CardPrice, CardDesc, isSpell, isFoil);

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