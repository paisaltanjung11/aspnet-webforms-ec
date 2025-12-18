using ProjectPSD.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectPSD.Factory
{
    public class TransactionHeaderFactory
    {
        public static TransactionHeader createTransactionHeader(DateTime TransactionDate, int CustomerID, string status)
        {
            TransactionHeader transactionHeader = new TransactionHeader();
            transactionHeader.TransactionDate = TransactionDate;
            transactionHeader.CustomerID = CustomerID;
            transactionHeader.Status = status;
            return transactionHeader;
        }
    }
}