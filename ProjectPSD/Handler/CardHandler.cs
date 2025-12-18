using ProjectPSD.Model;
using ProjectPSD.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectPSD.Handler
{
    public class CardHandler
    {
        public static void insertCard(string CardName, int CardPrice, string CardDesc, string CardType, bool isFoil)
        {
            byte[] isFoilByte;
            if(isFoil)
            {
                isFoilByte = new byte[] { 1 };
            }
            else
            {
                isFoilByte = new byte[] { 0 };
            }
            
            CardRepository.insertCard(CardName, CardPrice, CardDesc, CardType, isFoilByte);
        }

        public static void updateCard(int CardID, string CardName, int CardPrice, string CardDesc, string CardType, bool isFoil)
        {
            byte[] isFoilByte;
            if (isFoil)
            {
                isFoilByte = new byte[] { 1 };
            }
            else
            {
                isFoilByte = new byte[] { 0 };
            }

            CardRepository.updateCard(CardID, CardName, CardPrice, CardDesc, CardType, isFoilByte);
        }

        public static void deleteCard(int CardID)
        {
            CardRepository.deleteCard(CardID);
        }

        public static List<Card> getCards()
        {
            return CardRepository.getCards();
        }

        public static Card getCardByID(int CardID)
        {
            return CardRepository.getCardByID(CardID);
        }

        public static List<Card> searchCardsByName(String search)
        {
            return CardRepository.searchCardsByName(search);
        }
    }
}