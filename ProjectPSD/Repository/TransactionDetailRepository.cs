using ProjectPSD.Factory;
using ProjectPSD.Model;
using System;
using System.Collections.Generic;
using System.EnterpriseServices.Internal;
using System.Linq;
using System.Web;

namespace ProjectPSD.Repository
{
    public class TransactionDetailRepository
    {
        private static LOrdCardShopEntities1 db = new LOrdCardShopEntities1();
        public static void insertTransactionDetail(int TransactionID, int CardID, int Quantity)
        {
            TransactionDetail transactionDetail = TransactionDetailFactory.createTransactionDetail(TransactionID, CardID, Quantity);
            db.TransactionDetails.Add(transactionDetail);
            db.SaveChanges();
        }

        public static TransactionDetail getTransactionDetailByTransactionID(int TransactionID)
        {
            return db.TransactionDetails.FirstOrDefault(t => t.TransactionID == TransactionID);
        }
    }
}