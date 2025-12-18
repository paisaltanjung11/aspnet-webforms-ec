using ProjectPSD.Factory;
using ProjectPSD.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectPSD.Repository
{ 
    public class CardRepository
    {
        private static LOrdCardShopEntities1 db = new LOrdCardShopEntities1();

        public static void insertCard(string CardName, int CardPrice, string CardDesc, string CardType, byte[] isFoil)
        {
            Card card = CardFactory.createCard(CardName, CardPrice, CardDesc, CardType, isFoil);
            db.Cards.Add(card);
            db.SaveChanges();
        }

        public static void updateCard(int CardID, string CardName, int CardPrice, string CardDesc, string CardType, byte[] isFoil)
        {
            Card card = getCardByID(CardID);
            card.CardName = CardName;
            card.CardPrice = CardPrice;
            card.CardDesc = CardDesc;
            card.CardType = CardType;
            card.isFoil = isFoil;

            db.SaveChanges();
        }

        public static void deleteCard(int CardID)
        {
            Card card = getCardByID(CardID);
            db.Cards.Remove(card);
            db.SaveChanges();
        }

        public static List<Card> getCards()
        {
            return db.Cards.ToList();
        }

        public static Card getCardByID(int CardID)
        {
            return db.Cards.Find(CardID);
        }

        public static List<Card> searchCardsByName(string search)
        {
            return db.Cards.Where(c => c.CardName.Contains(search)).ToList();
        }
    }
}