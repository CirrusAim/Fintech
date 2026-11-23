using OnyxPaymentSystem.Models;
using OnyxPaymentSystem.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace OnyxPaymentSystem.Services
{
    public interface IPaymentService
    {
        Task<PaymentResult> ProcessPayment(EncryptedPaymentRequest request);
        Task<List<PaymentResult>> GetTransactionHistory();
    }

    public class PaymentService : IPaymentService
    {
        private readonly ITransactionRepository _transactionRepository;
        private readonly ISecurityService _securityService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<PaymentService> _logger;

        public PaymentService(
            ITransactionRepository transactionRepository,
            ISecurityService securityService,
            IConfiguration configuration,
            ILogger<PaymentService> logger)
        {
            _transactionRepository = transactionRepository;
            _securityService = securityService;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<PaymentResult> ProcessPayment(EncryptedPaymentRequest request)
        {
            try
            {
                var paymentRequest = await _securityService.DecryptPaymentData(request);
                var result = new PaymentResult
                {
                    TransactionId = Guid.NewGuid().ToString(),
                    Status = "Approved",
                    Message = "Payment processed successfully.",
                    Amount = paymentRequest.Amount,
                    Currency = paymentRequest.Currency,
                    TransactionDateTime = paymentRequest.TransactionDateTime
                };
                await _transactionRepository.SaveTransaction(result);
                _logger.LogInformation("Payment processed successfully. Transaction ID: {TransactionId}", result.TransactionId);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing payment.");
                return new PaymentResult
                {
                    TransactionId = Guid.NewGuid().ToString(),
                    Status = "Failed",
                    Message = "An error occurred while processing your payment. Please try again later."
                };
            }
        }

        public async Task<List<PaymentResult>> GetTransactionHistory()
        {
            return await _transactionRepository.GetTransactions();
        }

        private string GenerateSTAN()
        {
            return DateTime.UtcNow.Ticks.ToString().Substring(0, 6);
        }

        private string GenerateRetrievalReferenceNumber()
        {
            return DateTime.UtcNow.Ticks.ToString().Substring(0, 12);
        }

        private string GenerateAuthorizationId()
        {
            return new Random().Next(100000, 999999).ToString();
        }

        private string MaskCardNumber(string cardNumber)
        {
            if (string.IsNullOrEmpty(cardNumber) || cardNumber.Length < 4)
                return cardNumber;

            return new string('*', cardNumber.Length - 4) + cardNumber.Substring(cardNumber.Length - 4);
        }
    }

    public class ISO8583Message
    {
        public string MTI { get; set; }
        public string ProcessingCode { get; set; }
        public decimal Amount { get; set; }
        public DateTime TransmissionDateTime { get; set; }
        public string STAN { get; set; }
        public string LocalTransactionTime { get; set; }
        public string LocalTransactionDate { get; set; }
        public string MerchantType { get; set; }
        public string POSEntryMode { get; set; }
        public string POSConditionCode { get; set; }
        public string AcquiringInstitutionId { get; set; }
        public string RetrievalReferenceNumber { get; set; }
        public string AuthorizationIdResponse { get; set; }
        public string ResponseCode { get; set; }
        public string CardAcceptorTerminalId { get; set; }
        public string CardAcceptorId { get; set; }
        public string CardAcceptorName { get; set; }
        public Dictionary<string, string> AdditionalData { get; set; }
    }
} 