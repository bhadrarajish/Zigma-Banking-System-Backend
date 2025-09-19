using System;

namespace BankingSystemAPI.Models
{
    public class Beneficiary
    {
        public int BeneficiaryId { get; set; }
        public string NickName { get; set; } = string.Empty;
        public string AccountNumber { get; set; } = string.Empty;
        public string BankName { get; set; } = string.Empty;
        public string IFSC { get; set; } = string.Empty;
        public string CustomerCRN { get; set; } = string.Empty;
        public BeneficiaryStatus Status { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

    
    }
    public enum BeneficiaryStatus
    {
        Pending,
        Approved,
        Rejected
    }
}
