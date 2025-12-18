using ProjectPSD.Factory;
using ProjectPSD.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Web;

namespace ProjectPSD.Repository
{
    public class CartRepository
    {
        private static LOrdCardShopEntities1 db = new LOrdCardShopEntities1();
        public static void insertCart(int CardID, int UserID, int Quantity)
        {
            Cart cart = CartsFactory.createCart(CardID, UserID, Quantity);
            db.Carts.Add(cart);
            db.SaveChanges();
        }

        public static void updateCart(int CardID, int UserID, int Quantity)
        {
            Cart cart = getCart(CardID, UserID);
            cart.Quantity = Quantity;
            db.SaveChanges();
        }

        public static void deleteCart(int CardID, int UserID)
        {
            Cart cart = getCart(CardID, UserID);
            db.Carts.Remove(cart);
            db.SaveChanges();
        }

        public static Cart getCart(int CardID, int UserID)
        {
            return db.Carts.FirstOrDefault(c => c.CardID == CardID && c.UserID == UserID);
        }

        public static List<Cart> getUsersCarts(int UserID)
        {
            return db.Carts.Where(c => c.UserID == UserID).ToList();
        }
    }
}