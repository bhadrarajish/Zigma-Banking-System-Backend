using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BankingSystemAPI.Data;
using BankingSystemAPI.Models;

namespace BankingSystemAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly BankDbContext _context;

        public AdminController(BankDbContext context)
        {
            _context = context;
        }

        // Admin Login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] Admin admin)
        {
            var found = await _context.Admins
                .FirstOrDefaultAsync(a => a.Username == admin.Username && a.Password == admin.Password);

            if (found == null)
                return Unauthorized("Invalid credentials.");

            return Ok("Login successful.");
        }

        // Get pending beneficiaries
        [HttpGet("pending-beneficiaries")]
        public async Task<IActionResult> GetPendingBeneficiaries()
        {
            var pending = await _context.Beneficiaries
                .Where(b => b.Status == BeneficiaryStatus.Pending)
                .ToListAsync();

            return Ok(pending);
        }

        // Approve beneficiary
        [HttpPost("approve-beneficiary/{id}")]
        public async Task<IActionResult> ApproveBeneficiary(int id)
        {
            var beneficiary = await _context.Beneficiaries.FindAsync(id);
            if (beneficiary == null) return NotFound();

            beneficiary.Status = BeneficiaryStatus.Approved;
            await _context.SaveChangesAsync();

            return Ok("Beneficiary approved.");
        }

        // Reject beneficiary
        [HttpPost("reject-beneficiary/{id}")]
        public async Task<IActionResult> RejectBeneficiary(int id)
        {
            var beneficiary = await _context.Beneficiaries.FindAsync(id);
            if (beneficiary == null) return NotFound();

            beneficiary.Status = BeneficiaryStatus.Rejected;
            await _context.SaveChangesAsync();

            return Ok("Beneficiary rejected.");
        }

        // ✅ NEW: Get Balance by CustomerId
        [HttpGet("balance/{customerId}")]
        public async Task<IActionResult> GetBalance(int customerId)
        {
            // 🔹 Check account using CustomerId
            var account = await _context.Accounts.FirstOrDefaultAsync(a => a.CustomerId == customerId);
            if (account == null) return NotFound("Account not found for given customer ID.");

            return Ok(new { Balance = account.Balance });
        }

        // ✅ Deposit money (uses CustomerId)
        [HttpPost("deposit/{customerId}")]
        public async Task<IActionResult> Deposit(int customerId, [FromBody] decimal amount)
        {
            var account = await _context.Accounts.FirstOrDefaultAsync(a => a.CustomerId == customerId);
            if (account == null) return NotFound("Account not found for given customer ID.");

            account.Balance += amount;
            await _context.SaveChangesAsync();

            return Ok($"Deposited {amount}. New balance: {account.Balance}");
        }

        // ✅ Withdraw money (uses CustomerId)
        [HttpPost("withdraw/{customerId}")]
        public async Task<IActionResult> Withdraw(int customerId, [FromBody] decimal amount)
        {
            var account = await _context.Accounts.FirstOrDefaultAsync(a => a.CustomerId == customerId);
            if (account == null) return NotFound("Account not found for given customer ID.");

            if (account.Balance < amount) return BadRequest("Insufficient balance.");

            account.Balance -= amount;
            await _context.SaveChangesAsync();

            return Ok($"Withdrew {amount}. New balance: {account.Balance}");
        }
    }
}
