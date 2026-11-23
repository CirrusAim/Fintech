```mermaid
sequenceDiagram
    participant User
    participant Program
    participant PaymentService
    participant SecurityService
    participant HSMService
    participant TransactionRepository
    participant PaymentDbContext
    participant SQLServer

    User->>Program: Select "Process Payment"
    Program->>User: Request Card Number
    User->>Program: Enter Card Number
    Program-->>User: Validate Card Number (loop until valid)
    Program->>User: Request Amount
    User->>Program: Enter Amount
    Program-->>User: Validate Amount (loop until valid)
    Program->>User: Request Currency
    User->>Program: Enter Currency
    Program-->>User: Validate Currency (loop until valid)

    Program->>SecurityService: EncryptPaymentData(PaymentRequest)
    SecurityService->>HSMService: EncryptAsync(CardNumber, PAYMENT_KEY)
    HSMService-->>SecurityService: Encrypted CardNumber
    SecurityService->>HSMService: EncryptAsync(Amount, PAYMENT_KEY)
    HSMService-->>SecurityService: Encrypted Amount
    SecurityService->>HSMService: EncryptAsync(Currency, PAYMENT_KEY)
    HSMService-->>SecurityService: Encrypted Currency
    SecurityService->>SecurityService: GenerateHash(data)
    SecurityService-->>Program: EncryptedPaymentRequest

    Program->>PaymentService: ProcessPayment(EncryptedPaymentRequest)
    PaymentService->>SecurityService: DecryptPaymentData(EncryptedPaymentRequest)
    SecurityService->>HSMService: DecryptAsync(EncryptedCardNumber, PAYMENT_KEY)
    HSMService-->>SecurityService: Decrypted CardNumber
    SecurityService->>HSMService: DecryptAsync(EncryptedAmount, PAYMENT_KEY)
    HSMService-->>SecurityService: Decrypted Amount
    SecurityService->>HSMService: DecryptAsync(EncryptedCurrency, PAYMENT_KEY)
    HSMService-->>SecurityService: Decrypted Currency
    SecurityService->>SecurityService: ValidateHash(data, hash)
    SecurityService-->>PaymentService: PaymentRequest (decrypted)

    PaymentService->>TransactionRepository: SaveTransaction(PaymentResult)
    TransactionRepository->>PaymentDbContext: Add(Transaction)
    PaymentDbContext->>SQLServer: INSERT INTO Transactions
    SQLServer-->>PaymentDbContext: Success/Failure
    PaymentDbContext-->>TransactionRepository: SaveChangesAsync()
    TransactionRepository-->>PaymentService: Success/Failure
    PaymentService-->>Program: PaymentResult
    Program->>User: Display Payment Result

    alt View Transaction History Flow
        User->>Program: Select "View Transaction History"
        Program->>PaymentService: GetTransactionHistory()
        PaymentService->>TransactionRepository: GetTransactions()
        TransactionRepository->>PaymentDbContext: Get all Transactions
        PaymentDbContext->>SQLServer: SELECT * FROM Transactions
        SQLServer-->>PaymentDbContext: Transaction Records
        PaymentDbContext-->>TransactionRepository: Transaction Records
        TransactionRepository-->>PaymentService: List<PaymentResult>
        PaymentService-->>Program: List<PaymentResult>
        Program->>User: Display Transaction History
    end
``` 