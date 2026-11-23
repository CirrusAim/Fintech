using System.ComponentModel.DataAnnotations;

namespace OnyxPaymentSystem.Models
{
    public class PaymentRequest
    {
        [Required]
        [RegularExpression(@"^\d{16}$", ErrorMessage = "Card number must be exactly 16 digits.")]
        public string CardNumber { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0.")]
        public decimal Amount { get; set; }

        [Required]
        [RegularExpression(@"^[A-Z]{3}$", ErrorMessage = "Currency must be a valid ISO 4217 code (e.g., USD).")]
        public string Currency { get; set; }

        public DateTime TransactionDateTime { get; set; }
    }

    public class EncryptedPaymentRequest
    {
        public string EncryptedCardNumber { get; set; } = string.Empty;
        public string EncryptedAmount { get; set; } = string.Empty;
        public string EncryptedCurrency { get; set; } = string.Empty;
        public DateTime TransactionDateTime { get; set; }
        public string Hash { get; set; } = string.Empty;
        public string IV { get; set; } = string.Empty;
    }

    public class PaymentResult
    {
        public string TransactionId { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Currency { get; set; } = string.Empty;
        public DateTime TransactionDateTime { get; set; }
    }

    public class PaymentResponse
    {
        public string TransactionId { get; set; }
        public string Status { get; set; }
        public string Message { get; set; }
        public DateTime ProcessedDateTime { get; set; }
    }

    public class Transaction
    {
        public string TransactionId { get; set; }
        public string MaskedCardNumber { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; }
        public string Status { get; set; }
        public DateTime TransactionDateTime { get; set; }
        public string ResponseCode { get; set; }
        public string AuthorizationCode { get; set; }
    }
} 