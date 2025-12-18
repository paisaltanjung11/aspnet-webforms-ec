using ProjectPSD.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectPSD.Factory
{
    public class CartsFactory
    {
        public static Cart createCart(int CardID, int UserID, int Quantity)
        {
            Cart cart = new Cart();
            cart.CardID = CardID;
            cart.UserID = UserID;
            cart.Quantity = Quantity;

            return cart;
        }
    }
}