# eMudhra Signer Gateway Integration

A comprehensive guide and implementation examples for integrating with eMudhra's Signer Gateway Service (ESGS) - a secure automated digital signing solution supporting multiple signature types (dSign, eSign, eSignature).

[![Documentation](https://img.shields.io/badge/docs-latest-blue.svg)](./docs/INTEGRATION_GUIDE.md)
[![Demo Project](https://img.shields.io/badge/status-demo-orange.svg)](https://github.com/yourusername/emsigner-gateway-integration)

## 🎯 Overview

eMudhra Signer Gateway enables seamless digital signature integration into your applications through secure HTTPS POST requests. This repository provides language-agnostic documentation and implementation examples across multiple programming languages.

### **Supported Signature Types**
- **dSign**: Digital signatures using crypto tokens and licensed Certifying Authority certificates
- **eSign v3**: eMudhra KYC-based signing
- **eSign v2.1**: Aadhaar-based signing (India only)
- **eSignature**: Widely accepted in international markets
- **eIDAS**: European digital signature standard

### **Supported Document Types**
- PDF documents
- XML files
- DATA/Text formats
- HASH-based signing

## 📚 Documentation

- **[Integration Guide](./docs/INTEGRATION_GUIDE.md)** - Detailed step-by-step integration process
- **[API Reference](./docs/API_REFERENCE.md)** - Complete API documentation
- **[Security Architecture](./docs/SECURITY.md)** - Encryption and security details
- **[Error Handling](./docs/ERROR_HANDLING.md)** - Error codes and troubleshooting

## 🚀 Quick Start

### Prerequisites
1. **eMudhra Account**: Sign up at [emsigner.com](https://www.emsigner.com)
2. **AuthToken**: Generate from your eMudhra dashboard
3. **Public Certificate**: Download the encryption certificate
4. **Subscription**: Purchase signature counters

### Basic Flow

```mermaid
sequenceDiagram
    participant App as Your Application
    participant ESGS as eMudhra Gateway
    participant User as End User

    App->>App: 1. Generate Session Key
    App->>App: 2. Encrypt JSON Data
    App->>App: 3. Generate Hash
    App->>App: 4. Encrypt Hash
    App->>App: 5. Encrypt Session Key
    App->>ESGS: 6. POST Request (Params 1,2,3)
    ESGS->>User: Display Signing Interface
    User->>ESGS: Complete Signature
    ESGS->>App: 7. Return Encrypted Signed Data
    App->>App: 8. Decrypt with Session Key
    App->>User: Download Signed Document
```

## 💻 Implementation Examples

### Current Implementations
- ✅ [**.NET Core 8.0**](./dotnet/) - Complete implementation with MVC

### Planned Implementations
- 🔄 **Java** - Coming soon
- 🔄 **Python** - Coming soon
- 🔄 **Node.js** - Coming soon
- 🔄 **PHP** - Coming soon
- 🔄 **Ruby** - Coming soon

**Want to contribute an implementation in your language?** See [CONTRIBUTING.md](./CONTRIBUTING.md)

## 🔐 Security Features

- **AES-256 Encryption**: Symmetric encryption for data
- **RSA Encryption**: Asymmetric encryption for session keys
- **SHA-256 Hashing**: Data integrity verification
- **HTTPS Only**: Secure communication protocol
- **No Server Storage**: User data never stored on gateway servers
- **Session-based Keys**: Unique encryption key per transaction

## 📦 Installation

### .NET Core Example

```bash
# Clone the repository
git clone https://github.com/yourusername/emsigner-gateway-integration.git

# Navigate to .NET implementation
cd emsigner-gateway-integration/dotnet

# Restore packages
dotnet restore

# Update configuration
# Add your AuthToken and certificate path in appsettings.json

# Run the application
dotnet run
```

## 🔧 Configuration

### Required Configuration
```json
{
  "eMudhra": {
    "AuthToken": "your-auth-token-here",
    "CertificatePath": "path/to/certificate.cer",
    "GatewayUrl": "https://demogateway-core.emsigner.com/Secure/index",
    "SuccessUrl": "/emSigner/emSignerResponse",
    "FailureUrl": "/Error",
    "CancelUrl": "/Cancel"
  }
}
```

## 📖 Integration Steps (Language Agnostic)

### Step 1: Generate Unique Session Key
Generate a random 256-bit AES key for each transaction.

### Step 2: Prepare and Encrypt JSON Data
Create JSON with all required parameters and encrypt using the session key.

### Step 3: Generate Data Hash
Create SHA-256 hash of the JSON data for integrity verification.

### Step 4: Encrypt Hash
Encrypt the generated hash with the session key.

### Step 5: Encrypt Session Key
Encrypt the session key using RSA with eMudhra's public certificate.

### Step 6: Send HTTPS POST Request
Post the three encrypted parameters to the eMudhra Gateway.

### Step 7: Decrypt Response
Receive and decrypt the signed document using the stored session key.

**[See detailed implementation guide →](./docs/INTEGRATION_GUIDE.md)**

## 🌐 Environment URLs

| Environment | URL |
|------------|-----|
| Test/Demo | `https://demogateway-core.emsigner.com/Secure/index` |
| Production | `https://emgateway.emsigner.com/` |

## 📊 API Endpoints

### Transaction Status API
```
GET /api/TransactionStatusRequest
```
Retrieve the status of a signing transaction.

### Signed Data Request API
```
GET /api/SignedDataRequest
```
Retrieve signed document data for completed transactions.

**[Complete API Documentation →](./docs/API_REFERENCE.md)**

## 🐛 Error Handling

Common error codes:
- `104`: Invalid AuthToken
- `105`: Not subscribed to VAS item
- `106`: Cancelled by user
- `107`: Invalid parameters
- `108`: Reference number already used
- `109`: Invalid request (decryption failed)

**[Full error reference →](./docs/ERROR_HANDLING.md)**

## 🤝 Contributing

We welcome contributions! Whether it's:
- Adding implementations in new languages
- Improving documentation
- Fixing bugs
- Adding examples

Please read [CONTRIBUTING.md](./CONTRIBUTING.md) for details.

## 📄 About This Project

This is a **demonstration project** created based on the official eMudhra Signer Gateway Integration documentation (Version 2.0, September 2024). It serves as an educational resource and implementation reference for developers.

## 🆘 Support

- **Documentation Issues**: [Open an issue](https://github.com/yourusername/emsigner-gateway-integration/issues)
- **eMudhra Support**: Visit [eMudhra Support](https://www.emudhra.com)
- **Integration Help**: Check the [Wiki](https://github.com/yourusername/emsigner-gateway-integration/wiki)

## 📞 Contact

- **Official Website**: [www.emudhra.com](https://www.emudhra.com)
- **Product Page**: [emsigner.com](https://www.emsigner.com)

## ⭐ Show Your Support

If this project helped you, please give it a ⭐ on GitHub!

---

**Disclaimer**: This is an unofficial community-driven integration guide. For official documentation, please refer to eMudhra's official resources.
