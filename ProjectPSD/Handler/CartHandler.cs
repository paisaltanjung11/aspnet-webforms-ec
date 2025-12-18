using ProjectPSD.Model;
using ProjectPSD.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectPSD.Handler
{
    public class CartHandler
    {
        public static void insertCart(int CardID, int UserID, int Quantity)
        {
            Cart cart = CartRepository.getCart(CardID, UserID);

            if(cart == null)
            {
                CartRepository.insertCart(CardID, UserID, Quantity);
            }
            else
            {
                CartRepository.updateCart(CardID, UserID, Quantity + 1);
            }
        }

        public static void increaseQuantity(int CardID, int UserID)
        {
            Cart cart = CartRepository.getCart(CardID, UserID);

            CartRepository.updateCart(CardID, UserID, cart.Quantity + 1);
        }

        public static void descreaseQuantity(int CardID, int UserID)
        {
            Cart cart = CartRepository.getCart(CardID, UserID);
            if(cart.Quantity == 1)
            {
                CartRepository.deleteCart(CardID, UserID);
            }
            else
            {
                CartRepository.updateCart(CardID, UserID, cart.Quantity - 1);
            }
        }

        public static List<Cart> getUsersCarts(int UserID)
        {
            return CartRepository.getUsersCarts(UserID);
        }

        public static void clearUsersCarts(int UserID)
        {
            List<Cart> carts = getUsersCarts(UserID);

            foreach(Cart cart in carts)
            {
                CartRepository.deleteCart(cart.CardID, cart.UserID);
            }
        }
    }
}