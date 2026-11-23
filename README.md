# Onyx Payment System

A secure payment processing system built with .NET that implements industry-standard security protocols and best practices.

## Features

- Secure payment processing with PA-DSS compliance
- ISO 8583 message handling for payment transactions
- FIPS 140-2 compliant encryption
- OWASP security best practices
- Support for HSM integration (PKCS#11)
- Transaction history tracking
- Secure card data handling

## Security Features

- AES encryption for sensitive data
- SHA-256 hashing for data integrity
- Card number masking
- Secure key management
- Data validation and sanitization
- Audit logging

## Prerequisites

- .NET 8.0 SDK or later
- Visual Studio 2022 or later (recommended)

## Configuration

1. Copy `appsettings.example.json` to `appsettings.json` (root and `OnyxPaymentSystem/`) and fill in your security settings:
   - Generate a secure 32-byte encryption key
   - Generate a secure 16-byte initialization vector
   - Update merchant and terminal IDs
   - Do not commit `appsettings.json`; only the example files belong in git

2. In a production environment:
   - Store encryption keys in a Hardware Security Module (HSM)
   - Use secure key management services
   - Implement proper logging and monitoring
   - Set up proper network security

## Running the Application

1. Clone the repository
2. Navigate to the project directory
3. Run the following commands:

```bash
dotnet restore
dotnet build
dotnet run
```

## Security Considerations

- Never store encryption keys in source code
- Use proper key rotation policies
- Implement proper access controls
- Follow PCI DSS guidelines
- Regular security audits
- Monitor for suspicious activities

## Testing

The application includes basic test cases. To run the tests:

```bash
dotnet test
```

## Contributing

1. Fork the repository
2. Create a feature branch
3. Commit your changes
4. Push to the branch
5. Create a Pull Request

## License

This project is licensed under the MIT License - see the LICENSE file for details.

## Disclaimer

This is a demonstration application. For production use, ensure all security measures are properly implemented and validated according to industry standards and regulations. 