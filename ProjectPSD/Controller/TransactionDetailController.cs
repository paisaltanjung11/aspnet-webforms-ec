using ProjectPSD.Handler;
using ProjectPSD.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectPSD.Controller
{
    public class TransactionDetailController
    {
        public static void insertTransactionDetail(int TransactionID, int CardID, int Quantity)
        {
            TransactionDetailHandler.insertTransactionDetail(TransactionID, CardID, Quantity);
        }

        public static TransactionDetail getTransactionDetailByTransactionID(int TransactionID)
        {
            return TransactionDetailHandler.getTransactionDetailByTransactionID(TransactionID);
        }
    }
}