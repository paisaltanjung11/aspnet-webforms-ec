using ProjectPSD.Factory;
using ProjectPSD.Model;
using System;
using System.Collections.Generic;
using System.EnterpriseServices.Internal;
using System.Linq;
using System.Web;

namespace ProjectPSD.Repository
{
    public class TransactionHeaderRepository
    {
        private static LOrdCardShopEntities1 db = new LOrdCardShopEntities1();
        public static void insertTransactionHeader(DateTime TransactionDate, int CustomerID, string status)
        {
            TransactionHeader transactionHeader = TransactionHeaderFactory.createTransactionHeader(TransactionDate, CustomerID, status);
            db.TransactionHeaders.Add(transactionHeader);
            db.SaveChanges();
        }

        public static int getLastIndex()
        {
            return db.TransactionHeaders.OrderByDescending(t => t.TransactionID).FirstOrDefault().TransactionID;
        }

        public static List<TransactionHeader> getTransactionHeadersByUserID(int UserID)
        {
            return db.TransactionHeaders.Where(t => t.CustomerID == UserID).ToList();
        }

        public static List<TransactionHeader> getTransactionHeaders()
        {
            return db.TransactionHeaders.ToList();
        }

        public static List<TransactionHeader> getTransactionHeadersByStatus(string Status)
        {
            return db.TransactionHeaders.Where(t => t.Status == Status).ToList();
        }

        public static TransactionHeader getTransactionHeaderByTransactionID(int TransactionID)
        {
            return db.TransactionHeaders.Find(TransactionID);
        }

        public static void updateTransactionHeader(int TransactionID, DateTime TransactionDate, int CustomerID, string Status)
        {
            TransactionHeader transactionHeader = getTransactionHeaderByTransactionID(TransactionID);

            transactionHeader.TransactionDate = TransactionDate;
            transactionHeader.CustomerID = CustomerID;
            transactionHeader.Status = Status;

            db.SaveChanges();
        }
    }
}