using ProjectPSD.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectPSD.Factory
{
    public class TransactionDetailFactory
    {
        public static TransactionDetail createTransactionDetail(int TransactionID, int CardID, int Quantity)
        {
            TransactionDetail transactionDetail = new TransactionDetail();
            transactionDetail.TransactionID = TransactionID;
            transactionDetail.CardID = CardID;
            transactionDetail.Quantity = Quantity;

            return transactionDetail;
        }
    }
}