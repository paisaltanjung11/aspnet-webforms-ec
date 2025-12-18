using ProjectPSD.Handler;
using ProjectPSD.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectPSD.Controller
{
    public class CardController
    {
        
        public static List<Card> getCards()
        {
            return CardHandler.getCards();
        }

        public static Card getCardByID(int CardID)
        {
            return CardHandler.getCardByID(CardID);
        }

        public static List<Card> searchCardsByName(string search)
        {
            return CardHandler.searchCardsByName(search);
        }

        public static string insertCard(string CardName, int CardPrice, string CardDesc, bool isSpell, bool isFoil)
        {
            if(CardName.Length <= 5 || CardName.Length >= 30 || !CardName.All(c => Char.IsLetter(c) || Char.IsWhiteSpace(c)))
            {
                return "Card name length must be between 5 and 50 and alphabet with space only.";
            }
            else if (CardPrice < 10000)
            {
                return "Price must be greater or equal than 10000.";
            }
            else if(CardDesc == "")
            {
                return "Card description must not be empty";
            }
            else
            {
                string CardType;

                if(isSpell)
                {
                    CardType = "Spell";
                }
                else
                {
                    CardType = "Monster";
                }

                CardHandler.insertCard(CardName, CardPrice, CardDesc, CardType, isFoil);

                return "";
            }
        }

        public static string updateCard(int CardID, string CardName, int CardPrice, string CardDesc, bool isSpell, bool isFoil)
        {
            if (CardName.Length <= 5 || CardName.Length >= 30 || !CardName.All(c => Char.IsLetter(c) || Char.IsWhiteSpace(c)))
            {
                return "Card name length must be between 5 and 50 and alphabet with space only.";
            }
            else if (CardPrice < 10000)
            {
                return "Price must be greater or equal than 10000.";
            }
            else if (CardDesc == "")
            {
                return "Card description must not be empty";
            }
            else
            {
                string CardType;

                if (isSpell)
                {
                    CardType = "Spell";
                }
                else
                {
                    CardType = "Monster";
                }

                CardHandler.updateCard(CardID, CardName, CardPrice, CardDesc, CardType, isFoil);

                return "";
            }
        }

        public static void deleteCard(int CardID)
        {
            CardHandler.deleteCard(CardID);
        }
    }
}