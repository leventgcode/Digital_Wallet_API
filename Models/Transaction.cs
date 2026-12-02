using System.ComponentModel.DataAnnotations.Schema;

namespace DigitalWalletAPI.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public int? SenderWalletId { get; set; }
        public int? ReceiverWalletId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public string Type { get; set; } = string.Empty; // "Deposit", "Withdraw", "Transfer"
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Wallet? SenderWallet { get; set; }
        public Wallet? ReceiverWallet { get; set; }
    }
}