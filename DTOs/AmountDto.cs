using System.ComponentModel.DataAnnotations;

namespace DigitalWalletAPI.DTOs
{
    public class AmountDto
    {
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Tutar 0'dan büyük olmalıdır.")]
        public decimal Amount { get; set; }

        public string? Description { get; set; }
    }
}