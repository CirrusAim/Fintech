```mermaid
classDiagram
    class Program {
        +Main(string[] args)
        +CreateHostBuilder(string[] args)
        -RunMenu(IServiceProvider services)
        -ProcessPayment(IPaymentService, ISecurityService)
        -ViewTransactionHistory(IPaymentService)
    }

    class PaymentRequest {
        +string CardNumber
        +decimal Amount
        +string Currency
        +DateTime TransactionDateTime
    }

    class EncryptedPaymentRequest {
        +string EncryptedCardNumber
        +string EncryptedAmount
        +string EncryptedCurrency
        +DateTime TransactionDateTime
        +string Hash
        +string IV
    }

    class PaymentResult {
        +string TransactionId
        +string Status
        +string Message
        +decimal Amount
        +string Currency
        +DateTime TransactionDateTime
        +string CardNumber
    }

    class PaymentResponse {
        +string TransactionId
        +string Status
        +string Message
        +DateTime ProcessedDateTime
    }

    class Transaction {
        +string TransactionId
        +string MaskedCardNumber
        +decimal Amount
        +string Currency
        +string Status
        +DateTime TransactionDateTime
        +string ResponseCode
        +string AuthorizationCode
    }

    class IPaymentService {
        <<Interface>>
        +ProcessPayment(EncryptedPaymentRequest request)
        +GetTransactionHistory()
    }

    class PaymentService {
        -ITransactionRepository _transactionRepository
        -ISecurityService _securityService
        -IConfiguration _configuration
        -ILogger<PaymentService> _logger
        +ProcessPayment(EncryptedPaymentRequest request)
        +GetTransactionHistory()
    }

    class ISecurityService {
        <<Interface>>
        +EncryptPaymentData(PaymentRequest request)
        +DecryptPaymentData(EncryptedPaymentRequest encryptedRequest)
        +GenerateHash(string data)
        +ValidateHash(string data, string hash)
    }

    class SecurityService {
        -ILogger<SecurityService> _logger
        -IHSMService _hsmService
        -const string PaymentKeyId
        +EncryptPaymentData(PaymentRequest request)
        +DecryptPaymentData(EncryptedPaymentRequest encryptedRequest)
        +GenerateHash(string data)
        +ValidateHash(string data, string hash)
    }

    class IHSMService {
        <<Interface>>
        +ValidateKeyAsync(string keyId)
        +GenerateKeyAsync(string keyId)
        +GetKeyAsync(string keyId)
        +EncryptAsync(byte[] data, string keyId)
        +DecryptAsync(byte[] encryptedData, string keyId)
        +SignDataAsync(byte[] data, string keyId)
        +VerifySignatureAsync(byte[] data, byte[] signature, string keyId)
        +GenerateRandomAsync(int length)
    }

    class HSMService {
        -ILogger<HSMService> _logger
        -IConfiguration _configuration
        -Dictionary<string, byte[]> _keyStore
        -byte[] _masterKey
        +ValidateKeyAsync(string keyId)
        +GenerateKeyAsync(string keyId)
        +GetKeyAsync(string keyId)
        +EncryptAsync(byte[] data, string keyId)
        +DecryptAsync(byte[] encryptedData, string keyId)
        +SignDataAsync(byte[] data, string keyId)
        +VerifySignatureAsync(byte[] data, byte[] signature, string keyId)
        +GenerateRandomAsync(int length)
    }

    class ITransactionRepository {
        <<Interface>>
        +SaveTransaction(PaymentResult result)
        +GetTransactions()
    }

    class TransactionRepository {
        -PaymentDbContext _context
        -ILogger<TransactionRepository> _logger
        +SaveTransaction(PaymentResult result)
        +GetTransactions()
        -MaskCardNumber(string cardNumber)
        -GenerateAuthorizationCode()
        -GetStatusMessage(string status)
    }

    class PaymentDbContext {
        +DbSet<Transaction> Transactions
        +PaymentDbContext(DbContextOptions<PaymentDbContext> options)
    }

    class DesignTimeDbContextFactory {
        +CreateDbContext(string[] args)
    }
    
    class ISO8583Message {
        +string MTI
        +string ProcessingCode
        +decimal Amount
        +DateTime TransmissionDateTime
        +string STAN
        +string LocalTransactionTime
        +string LocalTransactionDate
        +string MerchantType
        +string POSEntryMode
        +string POSConditionCode
        +string AcquiringInstitutionId
        +string RetrievalReferenceNumber
        +string AuthorizationIdResponse
        +string ResponseCode
        +string CardAcceptorTerminalId
        +string CardAcceptorId
        +string CardAcceptorName
        +Dictionary<string, string> AdditionalData
    }

    Program ..> IPaymentService : uses
    Program ..> ISecurityService : uses
    Program ..> PaymentRequest : creates
    Program ..> PaymentResult : displays
    Program ..> EncryptedPaymentRequest : creates

    IPaymentService <|.. PaymentService
    PaymentService ..> ITransactionRepository : uses
    PaymentService ..> ISecurityService : uses
    PaymentService ..> IConfiguration : uses
    PaymentService ..> ILogger : uses
    PaymentService ..> EncryptedPaymentRequest : decrypts
    PaymentService ..> PaymentRequest : decrypts to
    PaymentService ..> PaymentResult : creates

    ISecurityService <|.. SecurityService
    SecurityService ..> IHSMService : uses
    SecurityService ..> ILogger : uses
    SecurityService ..> PaymentRequest : encrypts
    SecurityService ..> EncryptedPaymentRequest : creates
    SecurityService ..> PaymentResult : creates

    IHSMService <|.. HSMService
    HSMService ..> IConfiguration : uses
    HSMService ..> ILogger : uses

    ITransactionRepository <|.. TransactionRepository
    TransactionRepository ..> PaymentDbContext : uses
    TransactionRepository ..> PaymentResult : saves
    TransactionRepository ..> Transaction : maps to
    TransactionRepository ..> ILogger : uses

    PaymentDbContext -- Transaction : contains
    DesignTimeDbContextFactory ..> PaymentDbContext : creates
    DesignTimeDbContextFactory ..> IConfiguration : uses

    ISO8583Message ..> PaymentService : defined in 

    ```