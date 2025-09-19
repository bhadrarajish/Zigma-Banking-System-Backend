using System;

namespace BankingSystemAPI.Models
{
    public class Transaction
    {
        public int TransactionId { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public string Type { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Description { get; set; } = string.Empty;
        public int AccountId { get; set; }

        // Sender and receiver customer IDs
        public int SenderCustomerId { get; set; }
        public int ReceiverCustomerId { get; set; }

        // Navigation property
        public virtual Accounts? Account { get; set; }
    }
}
