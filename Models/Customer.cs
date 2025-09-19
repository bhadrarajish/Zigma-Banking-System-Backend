using System;
using System.Collections.Generic;

namespace BankingSystemAPI.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string CRN { get; set; } = string.Empty;
        public string AccountNumber { get; set; } = string.Empty;
        public string BranchName { get; set; } = string.Empty;
        public DateTime? LastLogin { get; set; }

       

        // Navigation properties
      //  public virtual ICollection<Beneficiary> Beneficiaries { get; set; } = new List<Beneficiary>();
        public virtual ICollection<Accounts> Accounts { get; set; } = new List<Accounts>();
    }
}
