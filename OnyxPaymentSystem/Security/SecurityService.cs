using System.Security.Cryptography;
using System.Text;
using OnyxPaymentSystem.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace OnyxPaymentSystem.Security
{
    public interface ISecurityService
    {
        Task<EncryptedPaymentRequest> EncryptPaymentData(PaymentRequest request);
        Task<PaymentRequest> DecryptPaymentData(EncryptedPaymentRequest encryptedRequest);
        string GenerateHash(string data);
        bool ValidateHash(string data, string hash);
    }

    public class SecurityService : ISecurityService
    {
        private readonly ILogger<SecurityService> _logger;
        private readonly IHSMService _hsmService;
        private const string PaymentKeyId = "PAYMENT_KEY";

        public SecurityService(
            ILogger<SecurityService> logger,
            IHSMService hsmService)
        {
            _logger = logger;
            _hsmService = hsmService;
            EnsurePaymentKeyExists().GetAwaiter().GetResult();
        }

        private async Task EnsurePaymentKeyExists()
        {
            if (!await _hsmService.ValidateKeyAsync(PaymentKeyId))
            {
                await _hsmService.GenerateKeyAsync(PaymentKeyId);
                _logger.LogInformation("Generated PAYMENT_KEY in HSM");
            }
        }

        public async Task<EncryptedPaymentRequest> EncryptPaymentData(PaymentRequest request)
        {
            var cardNumberBytes = Encoding.UTF8.GetBytes(request.CardNumber);
            var amountBytes = Encoding.UTF8.GetBytes(request.Amount.ToString("F2"));
            var currencyBytes = Encoding.UTF8.GetBytes(request.Currency);

            var encryptedCardNumber = await _hsmService.EncryptAsync(cardNumberBytes, PaymentKeyId);
            var encryptedAmount = await _hsmService.EncryptAsync(amountBytes, PaymentKeyId);
            var encryptedCurrency = await _hsmService.EncryptAsync(currencyBytes, PaymentKeyId);

            var dataToHash = $"{request.CardNumber}{request.Amount:F2}{request.Currency}{request.TransactionDateTime:O}";
            var hash = GenerateHash(dataToHash);

            return new EncryptedPaymentRequest
            {
                EncryptedCardNumber = Convert.ToBase64String(encryptedCardNumber),
                EncryptedAmount = Convert.ToBase64String(encryptedAmount),
                EncryptedCurrency = Convert.ToBase64String(encryptedCurrency),
                TransactionDateTime = request.TransactionDateTime,
                Hash = hash,
                IV = string.Empty // Not used in this minimal version
            };
        }

        public async Task<PaymentRequest> DecryptPaymentData(EncryptedPaymentRequest encryptedRequest)
        {
            var cardNumberBytes = await _hsmService.DecryptAsync(Convert.FromBase64String(encryptedRequest.EncryptedCardNumber), PaymentKeyId);
            var amountBytes = await _hsmService.DecryptAsync(Convert.FromBase64String(encryptedRequest.EncryptedAmount), PaymentKeyId);
            var currencyBytes = await _hsmService.DecryptAsync(Convert.FromBase64String(encryptedRequest.EncryptedCurrency), PaymentKeyId);

            var cardNumber = Encoding.UTF8.GetString(cardNumberBytes);
            var amount = decimal.Parse(Encoding.UTF8.GetString(amountBytes));
            var currency = Encoding.UTF8.GetString(currencyBytes);

            var dataToHash = $"{cardNumber}{amount:F2}{currency}{encryptedRequest.TransactionDateTime:O}";
            if (!ValidateHash(dataToHash, encryptedRequest.Hash))
                throw new CryptographicException("Data integrity check failed");

            return new PaymentRequest
            {
                CardNumber = cardNumber,
                Amount = amount,
                Currency = currency,
                TransactionDateTime = encryptedRequest.TransactionDateTime
            };
        }

        public string GenerateHash(string data)
        {
            var dataBytes = Encoding.UTF8.GetBytes(data);
            var hashBytes = SHA256.HashData(dataBytes);
            return Convert.ToBase64String(hashBytes);
        }

        public bool ValidateHash(string data, string hash)
        {
            var computedHash = GenerateHash(data);
            return computedHash == hash;
        }
    }
} 