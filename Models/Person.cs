namespace BankingSystemAPI.Models
{
    public class Person
    {
        public int Id { get; set; }
        public string Registraion { get; set; } = string.Empty;
        public string Beneficiary { get; set; } = string.Empty;
        public string FundTransfer { get; set; } = string.Empty;
    }
}
