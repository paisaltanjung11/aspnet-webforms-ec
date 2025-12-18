using ProjectPSD.Handler;
using ProjectPSD.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectPSD.Controller
{
    public class CartController
    {
        public static void insertCart(int CardID, int UserID, int Quantity)
        {
            CartHandler.insertCart(CardID, UserID, Quantity);
        }

        public static void increaseQuantity(int CardID, int UserID)
        {
            
            CartHandler.increaseQuantity(CardID, UserID);
        }

        public static void decreaseQuantity(int CardID, int UserID)
        {
            CartHandler.descreaseQuantity(CardID, UserID);
        }

        public static List<Cart> getUsersCarts(int UserID)
        {
            return CartHandler.getUsersCarts(UserID);
        }

        public static void clearUsersCarts(int UserID)
        {
            CartHandler.clearUsersCarts(UserID);
        }
    }
}