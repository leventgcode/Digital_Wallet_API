using System.ComponentModel.DataAnnotations.Schema;

namespace DigitalWalletAPI.Models
{
    public class Wallet
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string WalletNumber { get; set; } = string.Empty;
        public string Currency { get; set; } = "TRY";

        [Column(TypeName = "decimal(18,2)")]
        public decimal Balance { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal DailyTransferLimit { get; set; } = 50000;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public User User { get; set; } = null!;
    }
}