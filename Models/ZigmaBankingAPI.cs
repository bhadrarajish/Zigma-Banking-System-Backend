using System;

namespace BankingSystemAPI.Models
{
    public class ZigmaBankingAPI
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string TransactionPassword { get; set; } = string.Empty;
        public DateTime? LastLogin { get; set; }
    }
}
