using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OnyxPaymentSystem.Services;
using OnyxPaymentSystem.Security;
using OnyxPaymentSystem.Models;
using Serilog;
using Serilog.Events;
using System.ComponentModel.DataAnnotations;

namespace OnyxPaymentSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
                .Enrich.FromLogContext()
                .WriteTo.Console()
                .WriteTo.File("logs/onyx-payment-system-.log", rollingInterval: RollingInterval.Day)
                .CreateLogger();

            try
            {
                Log.Information("Starting Onyx Payment System...");
                var host = CreateHostBuilder(args).Build();
                RunMenu(host.Services);
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Onyx Payment System terminated unexpectedly.");
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }

        private static void RunMenu(IServiceProvider services)
        {
            var paymentService = services.GetRequiredService<IPaymentService>();
            var securityService = services.GetRequiredService<ISecurityService>();

            while (true)
            {
                Console.WriteLine("\nOnyx Payment System Menu:");
                Console.WriteLine("1. Process Payment");
                Console.WriteLine("2. View Transaction History");
                Console.WriteLine("3. Exit");
                Console.Write("\nSelect an option: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ProcessPayment(paymentService, securityService);
                        break;
                    case "2":
                        ViewTransactionHistory(paymentService);
                        break;
                    case "3":
                        return;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }
        }

        private static async void ProcessPayment(IPaymentService paymentService, ISecurityService securityService)
        {
            try
            {
                string cardNumber;
                var paymentRequest = new PaymentRequest();
                var validationContext = new ValidationContext(paymentRequest, serviceProvider: null, items: null);
                var validationResults = new List<ValidationResult>();

                do
                {
                    Console.Write("Enter card number (16 digits): ");
                    cardNumber = Console.ReadLine();
                    paymentRequest.CardNumber = cardNumber;
                    
                    validationResults.Clear();
                    if (!Validator.TryValidateProperty(cardNumber, 
                        new ValidationContext(paymentRequest, null, null) { MemberName = "CardNumber" }, 
                        validationResults))
                    {
                        Console.WriteLine($"Error: {validationResults[0].ErrorMessage}");
                    }
                } while (validationResults.Any());

                decimal amount;
                do
                {
                    Console.Write("Enter amount (must be greater than 0): ");
                    if (!decimal.TryParse(Console.ReadLine(), out amount))
                    {
                        Console.WriteLine("Error: Please enter a valid number.");
                        continue;
                    }
                    paymentRequest.Amount = amount;
                    
                    validationResults.Clear();
                    if (!Validator.TryValidateProperty(amount, 
                        new ValidationContext(paymentRequest, null, null) { MemberName = "Amount" }, 
                        validationResults))
                    {
                        Console.WriteLine($"Error: {validationResults[0].ErrorMessage}");
                    }
                } while (validationResults.Any());

                string currency;
                do
                {
                    Console.Write("Enter currency (3 letters, e.g., USD): ");
                    currency = Console.ReadLine()?.ToUpper();
                    paymentRequest.Currency = currency;
                    
                    validationResults.Clear();
                    if (!Validator.TryValidateProperty(currency, 
                        new ValidationContext(paymentRequest, null, null) { MemberName = "Currency" }, 
                        validationResults))
                    {
                        Console.WriteLine($"Error: {validationResults[0].ErrorMessage}");
                    }
                } while (validationResults.Any());

                paymentRequest.TransactionDateTime = DateTime.UtcNow;

                var encryptedRequest = await securityService.EncryptPaymentData(paymentRequest);
                var result = await paymentService.ProcessPayment(encryptedRequest);

                Console.WriteLine($"\nPayment Result:");
                Console.WriteLine($"Transaction ID: {result.TransactionId}");
                Console.WriteLine($"Status: {result.Status}");
                Console.WriteLine($"Message: {result.Message}");
                Console.WriteLine($"Amount: {result.Amount} {result.Currency}");
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error processing payment");
                Console.WriteLine("An error occurred while processing the payment.");
            }
        }

        private static async void ViewTransactionHistory(IPaymentService paymentService)
        {
            try
            {
                var transactions = await paymentService.GetTransactionHistory();
                Console.WriteLine("\nTransaction History:");
                foreach (var transaction in transactions)
                {
                    Console.WriteLine($"\nTransaction ID: {transaction.TransactionId}");
                    Console.WriteLine($"Status: {transaction.Status}");
                    Console.WriteLine($"Amount: {transaction.Amount} {transaction.Currency.ToUpper()}");
                    Console.WriteLine($"Date: {transaction.TransactionDateTime}");
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error retrieving transaction history");
                Console.WriteLine("An error occurred while retrieving transaction history.");
            }
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .UseSerilog()
                .ConfigureServices((hostContext, services) =>
                {
                    services.AddSingleton<ITransactionRepository, TransactionRepository>();
                    services.AddSingleton<ISecurityService, SecurityService>();
                    services.AddSingleton<IHSMService, HSMService>();
                    services.AddSingleton<IPaymentService, PaymentService>();
                });
    }
}
