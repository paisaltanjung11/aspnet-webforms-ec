using ProjectPSD.Model;
using ProjectPSD.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectPSD.Handler
{
    public class TransactionDetailHandler
    {
        public static void insertTransactionDetail(int TransactionID, int CardID, int Quantity)
        {
            TransactionDetailRepository.insertTransactionDetail(TransactionID, CardID, Quantity);
        }

        public static TransactionDetail getTransactionDetailByTransactionID(int TransactionID)
        {
            return TransactionDetailRepository.getTransactionDetailByTransactionID(TransactionID);
        }
    }
}