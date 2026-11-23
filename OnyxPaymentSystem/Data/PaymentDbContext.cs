using Microsoft.EntityFrameworkCore;
using OnyxPaymentSystem.Models;

namespace OnyxPaymentSystem.Data
{
    public class PaymentDbContext : DbContext
    {
        public PaymentDbContext(DbContextOptions<PaymentDbContext> options)
            : base(options)
        {
        }

        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.HasKey(e => e.TransactionId);
                entity.Property(e => e.TransactionId).IsRequired();
                entity.Property(e => e.MaskedCardNumber).IsRequired();
                entity.Property(e => e.Amount).HasPrecision(18, 2);
                entity.Property(e => e.Currency).IsRequired().HasMaxLength(3);
                entity.Property(e => e.Status).IsRequired();
                entity.Property(e => e.TransactionDateTime).IsRequired();
                entity.Property(e => e.ResponseCode).HasMaxLength(2);
                entity.Property(e => e.AuthorizationCode).HasMaxLength(6);
            });
        }
    }
} 