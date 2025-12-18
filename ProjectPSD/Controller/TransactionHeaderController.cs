using ProjectPSD.Handler;
using ProjectPSD.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectPSD.Controller
{
    public class TransactionHeaderController
    {
        public static void insertTranscationHeader(DateTime TransactionDate, int CustomerID, string status)
        {
            TransactionHeaderHandler.insertTransactionHeader(TransactionDate, CustomerID, status);
        }

        public static int getLastIndex()
        {
            return TransactionHeaderHandler.getLastIndex();
        }

        public static List<TransactionHeader> getTransactionHeadersByUserID(int UserID)
        {
            return TransactionHeaderHandler.getTransactionHeadersByUserID(UserID);
        }

        public static List<TransactionHeader> getTransactionHeaders()
        {
            return TransactionHeaderHandler.getTransactionHeaders();
        }

        public static List<TransactionHeader> getTransactionHeadersByStatus(string Status)
        {
            return TransactionHeaderHandler.getTransactionHeadersByStatus(Status);
        }

        public static TransactionHeader getTransactionHeaderByTransactionID(int TransactionID)
        {
            return TransactionHeaderHandler.getTransactionHeaderByTransactionID((int)TransactionID);
        }

        public static void HandleTransaction(int TransactionID)
        {
            TransactionHeaderHandler.handleTransaction(TransactionID, "Handled");
        }
    }
}