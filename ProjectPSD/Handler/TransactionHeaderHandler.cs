using ProjectPSD.Model;
using ProjectPSD.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectPSD.Handler
{
    public class TransactionHeaderHandler
    {
        public static void insertTransactionHeader(DateTime TransactionDate, int CustomerID, string status)
        {
            TransactionHeaderRepository.insertTransactionHeader(TransactionDate, CustomerID, status);
        }

        public static int getLastIndex()
        {
            return TransactionHeaderRepository.getLastIndex();
        }

        public static List<TransactionHeader> getTransactionHeadersByUserID(int UserID)
        {
            return TransactionHeaderRepository.getTransactionHeadersByUserID(UserID);
        }

        public static List<TransactionHeader> getTransactionHeaders()
        {
            return TransactionHeaderRepository.getTransactionHeaders();
        }

        public static List<TransactionHeader> getTransactionHeadersByStatus(string Status)
        {
            return TransactionHeaderRepository.getTransactionHeadersByStatus(Status);
        }

        public static TransactionHeader getTransactionHeaderByTransactionID(int TransactionID)
        {
            return TransactionHeaderRepository.getTransactionHeaderByTransactionID(TransactionID);
        }

        public static void handleTransaction(int TransactionID, string Status)
        {
            TransactionHeader transactionHeader = TransactionHeaderRepository.getTransactionHeaderByTransactionID(TransactionID);
            TransactionHeaderRepository.updateTransactionHeader(TransactionID, transactionHeader.TransactionDate, transactionHeader.CustomerID, Status);
        }
    }
}