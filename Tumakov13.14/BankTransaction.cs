using System;

namespace tumakov11.BankTransaction
{ 
    public class BankTransaction
    {
        public DateTime TransactionDate { get; }
        public decimal Sum { get; }
        public string Description { get; }

        public BankTransaction(DateTime transactionDate, decimal sum, string description)
        {
            TransactionDate = transactionDate;
            Sum = sum;
            Description = description ?? string.Empty;
        }
    }
}

