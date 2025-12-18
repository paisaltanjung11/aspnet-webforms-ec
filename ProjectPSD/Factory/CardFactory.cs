using ProjectPSD.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectPSD.Factory
{
    public class CardFactory
    {
        public static Card createCard(string CardName, double CardPrice, string CardDesc, string CardType, byte[] isFoil)
        {
            Card card = new Card();
            card.CardName = CardName;
            card.CardPrice = CardPrice;
            card.CardDesc = CardDesc;
            card.CardType = CardType;
            card.isFoil = isFoil;

            return card;
        }
    }
}