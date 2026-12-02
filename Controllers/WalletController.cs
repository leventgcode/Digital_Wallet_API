using DigitalWalletAPI.Data;
using DigitalWalletAPI.DTOs;
using DigitalWalletAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace DigitalWalletAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class WalletController : ControllerBase
    {
        private readonly AppDbContext _context;

        public WalletController(AppDbContext context)
        {
            _context = context;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.Parse(userIdClaim!);
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetMyWallet()
        {
            var userId = GetCurrentUserId();
            var wallet = await _context.Wallets
                .Where(w => w.UserId == userId)
                .Select(w => new { w.Id, w.WalletNumber, w.Currency, w.Balance })
                .FirstOrDefaultAsync();

            if (wallet == null)
                return NotFound(new { message = "Cüzdan bulunamadı." });

            return Ok(wallet);
        }

        [HttpPost("deposit")]
        public async Task<IActionResult> Deposit([FromBody] AmountDto dto)
        {
            var userId = GetCurrentUserId();
            var wallet = await _context.Wallets.FirstOrDefaultAsync(w => w.UserId == userId);

            if (wallet == null)
                return NotFound(new { message = "Cüzdan bulunamadı." });

            wallet.Balance += dto.Amount;

            _context.Transactions.Add(new Transaction
            {
                SenderWalletId = null,
                ReceiverWalletId = wallet.Id,
                Amount = dto.Amount,
                Type = "Deposit",
                Description = dto.Description ?? "Para yatırma",
                CreatedAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();

            return Ok(new { message = "Para yatırma başarılı.", newBalance = wallet.Balance });
        }

        [HttpPost("withdraw")]
        public async Task<IActionResult> Withdraw([FromBody] AmountDto dto)
        {
            var userId = GetCurrentUserId();
            var wallet = await _context.Wallets.FirstOrDefaultAsync(w => w.UserId == userId);

            if (wallet == null)
                return NotFound(new { message = "Cüzdan bulunamadı." });

            if (wallet.Balance < dto.Amount)
                return BadRequest(new { message = "Yetersiz bakiye." });

            wallet.Balance -= dto.Amount;

            _context.Transactions.Add(new Transaction
            {
                SenderWalletId = wallet.Id,
                ReceiverWalletId = null,
                Amount = dto.Amount,
                Type = "Withdraw",
                Description = dto.Description ?? "Para çekme",
                CreatedAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();

            return Ok(new { message = "Para çekme başarılı.", newBalance = wallet.Balance });
        }

        [HttpPost("transfer")]
        public async Task<IActionResult> Transfer([FromBody] TransferDto dto)
        {
            var userId = GetCurrentUserId();
            var senderWallet = await _context.Wallets.FirstOrDefaultAsync(w => w.UserId == userId);

            if (senderWallet == null)
                return NotFound(new { message = "Gönderici cüzdanı bulunamadı." });

            var receiverWallet = await _context.Wallets
                .FirstOrDefaultAsync(w => w.WalletNumber == dto.ReceiverWalletNumber);

            if (receiverWallet == null)
                return NotFound(new { message = "Alıcı cüzdan numarası bulunamadı." });

            if (senderWallet.Id == receiverWallet.Id)
                return BadRequest(new { message = "Kendi cüzdanınıza transfer yapamazsınız." });

            if (senderWallet.Currency != receiverWallet.Currency)
                return BadRequest(new { message = "Farklı para birimleri arasında transfer desteklenmiyor." });

            if (senderWallet.Balance < dto.Amount)
                return BadRequest(new { message = "Yetersiz bakiye." });

            await using var dbTransaction = await _context.Database.BeginTransactionAsync();
            try
            {
                senderWallet.Balance -= dto.Amount;
                receiverWallet.Balance += dto.Amount;

                _context.Transactions.Add(new Transaction
                {
                    SenderWalletId = senderWallet.Id,
                    ReceiverWalletId = receiverWallet.Id,
                    Amount = dto.Amount,
                    Type = "Transfer",
                    Description = dto.Description ?? $"{senderWallet.WalletNumber} -> {receiverWallet.WalletNumber} transfer",
                    CreatedAt = DateTime.UtcNow
                });

                await _context.SaveChangesAsync();
                await dbTransaction.CommitAsync();

                return Ok(new
                {
                    message = "Transfer başarılı.",
                    remainingBalance = senderWallet.Balance
                });
            }
            catch
            {
                await dbTransaction.RollbackAsync();
                return StatusCode(500, new { message = "Transfer sırasında beklenmeyen bir hata oluştu." });
            }
        }

        [HttpGet("transactions")]
        public async Task<IActionResult> GetTransactions()
        {
            var userId = GetCurrentUserId();
            var wallet = await _context.Wallets.FirstOrDefaultAsync(w => w.UserId == userId);

            if (wallet == null)
                return NotFound(new { message = "Cüzdan bulunamadı." });

            var transactions = await _context.Transactions
                .Where(t => t.SenderWalletId == wallet.Id || t.ReceiverWalletId == wallet.Id)
                .OrderByDescending(t => t.CreatedAt)
                .Select(t => new
                {
                    t.Id,
                    t.Type,
                    Direction = t.ReceiverWalletId == wallet.Id ? "In" : "Out",
                    t.Amount,
                    SenderWalletNumber = t.SenderWallet != null ? t.SenderWallet.WalletNumber : null,
                    ReceiverWalletNumber = t.ReceiverWallet != null ? t.ReceiverWallet.WalletNumber : null,
                    t.Description,
                    t.CreatedAt
                })
                .ToListAsync();

            return Ok(transactions);
        }
    }
}