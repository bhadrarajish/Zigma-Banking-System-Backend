using BankingSystemAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BankingSystemAPI.Data
{
    public class BankDbContext : DbContext
    {
        public BankDbContext(DbContextOptions<BankDbContext> options)
            : base(options)
        {
        }

        // Use singular class names (as per your model files)
        public DbSet<Accounts> Accounts { get; set; }
        public DbSet<Beneficiary> Beneficiaries { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Person> Persons { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<ZigmaBankingAPI> ZigmaBankingAPIs { get; set; }
        public DbSet<Admin> Admins { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Map tables explicitly
            modelBuilder.Entity<Accounts>().ToTable("Accounts").HasKey(a => a.AccountId);
            modelBuilder.Entity<Beneficiary>().ToTable("Beneficiaries").HasKey(b => b.BeneficiaryId);
            modelBuilder.Entity<Customer>().ToTable("Customers").HasKey(c => c.CustomerId);
            modelBuilder.Entity<Person>().ToTable("Persons").HasKey(p => p.Id);
            modelBuilder.Entity<Transaction>().ToTable("Transactions").HasKey(t => t.TransactionId);
            modelBuilder.Entity<ZigmaBankingAPI>().ToTable("ZigmaBankingAPI").HasKey(z => z.Id);
            modelBuilder.Entity<Admin>().ToTable("Admins").HasKey(ad => ad.AdminId);
        }
    }
}
