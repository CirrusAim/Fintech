using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using OnyxPaymentSystem.Services;
using OnyxPaymentSystem.Security;
using OnyxPaymentSystem.Models;

class Program
{
    static async Task Main(string[] args)
    {
        var services = ConfigureServices();
        var serviceProvider = services.BuildServiceProvider();

        var paymentService = serviceProvider.GetRequiredService<IPaymentService>();
        var securityService = serviceProvider.GetRequiredService<ISecurityService>();

        Console.WriteLine("Onyx Payment System");
        Console.WriteLine("===================");

        while (true)
        {
            Console.WriteLine("\nSelect an option:");
            Console.WriteLine("1. Process Payment");
            Console.WriteLine("2. View Transaction History");
            Console.WriteLine("3. Exit");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    await ProcessPayment(paymentService, securityService);
                    break;
                case "2":
                    await ViewTransactionHistory(paymentService);
                    break;
                case "3":
                    return;
                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }
        }
    }

    private static IServiceCollection ConfigureServices()
    {
        var services = new ServiceCollection();
        
        // Add configuration
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        services.AddSingleton<IConfiguration>(configuration);
        services.AddSingleton<ISecurityService, SecurityService>();
        services.AddSingleton<IPaymentService, PaymentService>();
        services.AddSingleton<ITransactionRepository, TransactionRepository>();

        return services;
    }

    private static async Task ProcessPayment(IPaymentService paymentService, ISecurityService securityService)
    {
        try
        {
            Console.WriteLine("\nEnter payment details:");
            Console.Write("Card Number: ");
            var cardNumber = Console.ReadLine();
            
            Console.Write("Amount: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal amount))
            {
                Console.WriteLine("Invalid amount format.");
                return;
            }

            Console.Write("Currency (e.g., USD): ");
            var currency = Console.ReadLine();

            var paymentRequest = new PaymentRequest
            {
                CardNumber = cardNumber,
                Amount = amount,
                Currency = currency,
                TransactionDateTime = DateTime.UtcNow
            };

            // Encrypt sensitive data
            var encryptedRequest = await securityService.EncryptPaymentData(paymentRequest);
            
            // Process payment
            var result = await paymentService.ProcessPayment(encryptedRequest);
            
            Console.WriteLine($"\nPayment Status: {result.Status}");
            Console.WriteLine($"Transaction ID: {result.TransactionId}");
            Console.WriteLine($"Message: {result.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error processing payment: {ex.Message}");
        }
    }

    private static async Task ViewTransactionHistory(IPaymentService paymentService)
    {
        try
        {
            var transactions = await paymentService.GetTransactionHistory();
            
            Console.WriteLine("\nTransaction History:");
            Console.WriteLine("===================");
            
            foreach (var transaction in transactions)
            {
                Console.WriteLine($"Transaction ID: {transaction.TransactionId}");
                Console.WriteLine($"Amount: {transaction.Amount} {transaction.Currency}");
                Console.WriteLine($"Status: {transaction.Status}");
                Console.WriteLine($"Date: {transaction.TransactionDateTime}");
                Console.WriteLine("-------------------");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error retrieving transaction history: {ex.Message}");
        }
    }
} 