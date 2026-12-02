using System.ComponentModel.DataAnnotations;

namespace DigitalWalletAPI.DTOs
{
    public class TransferDto
    {
        [Required]
        public string ReceiverWalletNumber { get; set; } = string.Empty;

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Transfer tutarı 0'dan büyük olmalıdır.")]
        public decimal Amount { get; set; }

        public string? Description { get; set; }
    }
}