using System;

namespace BankingSystemAPI.Models
{
    public class Accounts
    {
        public int AccountId { get; set; }
        public string AccountName { get; set; } = string.Empty;
        public string BranchName { get; set; } = string.Empty;
        public decimal Balance { get; set; }
        public int CustomerId { get; set; }
        public string AccountNumber { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;

        // Navigation property
        public virtual Customer? Customer { get; set; }
    }
}
