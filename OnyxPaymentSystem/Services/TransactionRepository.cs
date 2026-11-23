using OnyxPaymentSystem.Models;

namespace OnyxPaymentSystem.Services
{
    public interface ITransactionRepository
    {
        Task SaveTransaction(PaymentResult result);
        Task<List<PaymentResult>> GetTransactions();
    }

    public class TransactionRepository : ITransactionRepository
    {
        private readonly List<PaymentResult> _transactions = new();

        public Task SaveTransaction(PaymentResult result)
        {
            _transactions.Add(result);
            return Task.CompletedTask;
        }

        public Task<List<PaymentResult>> GetTransactions()
        {
            return Task.FromResult(_transactions.ToList());
        }
    }
} 