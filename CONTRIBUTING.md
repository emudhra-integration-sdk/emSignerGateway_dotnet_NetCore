# Contributing to eMudhra Signer Gateway Integration

First off, thank you for considering contributing to this project! 🎉

This document provides guidelines for contributing implementations in different programming languages, improving documentation, or fixing bugs.

## 📋 Table of Contents

- [Code of Conduct](#code-of-conduct)
- [How Can I Contribute?](#how-can-i-contribute)
- [Language Implementation Guidelines](#language-implementation-guidelines)
- [Documentation Guidelines](#documentation-guidelines)
- [Pull Request Process](#pull-request-process)
- [Development Setup](#development-setup)

## Code of Conduct

This project adheres to a simple code of conduct: **Be respectful and constructive**. We're all here to learn and improve.

## How Can I Contribute?

### 🌐 Add a New Language Implementation

The most valuable contribution is implementing the eMudhra integration in a new programming language!

**Wanted implementations:**
- ✅ .NET Core (Complete)
- 🔄 Java
- 🔄 Python
- 🔄 Node.js/JavaScript
- 🔄 PHP
- 🔄 Ruby
- 🔄 Go
- 🔄 Rust
- 🔄 Any other language!

### 📝 Improve Documentation

- Fix typos or unclear explanations
- Add more code examples
- Create video tutorials
- Translate documentation to other languages
- Add FAQ items

### 🐛 Report Bugs

- Check if the issue already exists
- Provide clear reproduction steps
- Include error messages and logs (without sensitive data!)
- Specify language/framework versions

### 💡 Suggest Features

- Open an issue describing the feature
- Explain the use case
- Discuss implementation approach

## Language Implementation Guidelines

### Directory Structure

Each language implementation should follow this structure:

```
/language-name/
├── README.md                    # Language-specific setup
├── src/                         # Source code
│   ├── encryption/              # Encryption utilities
│   │   ├── AESEncryption.*      # AES encryption/decryption
│   │   ├── RSAEncryption.*      # RSA encryption
│   │   └── HashGenerator.*      # SHA-256 hashing
│   ├── models/                  # Data models
│   │   ├── SignRequest.*        # Request model
│   │   └── SignResponse.*       # Response model
│   └── client/                  # Main client
│       └── emSignerClient.*     # Gateway client
├── examples/                    # Usage examples
│   ├── simple-pdf-sign.*        # Basic example
│   └── advanced-features.*      # Advanced example
├── tests/                       # Unit tests
│   ├── encryption-tests.*
│   └── integration-tests.*
└── docs/                        # Language-specific docs
    └── SETUP.md
```

### Implementation Checklist

Your implementation should include:

#### ✅ Core Features
- [ ] **AES-256 Encryption/Decryption**
  - CBC or ECB mode
  - PKCS7 padding
  - 256-bit key size

- [ ] **RSA Encryption**
  - Load X.509 certificate
  - Extract public key
  - PKCS1 padding

- [ ] **SHA-256 Hashing**
  - Generate hash of JSON string
  - Return byte array

- [ ] **Session Key Generation**
  - Generate random 256-bit key
  - Cryptographically secure random generator

- [ ] **HTTP Client**
  - POST request to gateway
  - Handle form data encoding
  - HTTPS support

#### ✅ Models
- [ ] Request model with all mandatory fields
- [ ] Response model
- [ ] Error handling model

#### ✅ Examples
- [ ] Simple PDF signing example
- [ ] Multiple signature modes example
- [ ] Error handling example
- [ ] API usage example (optional)

#### ✅ Documentation
- [ ] README with installation steps
- [ ] Code comments explaining each step
- [ ] Example usage in README
- [ ] Dependencies list

#### ✅ Tests
- [ ] Encryption/decryption tests
- [ ] Hash generation tests
- [ ] Integration test (with demo environment)

### Code Quality Standards

#### Clean Code
```
// ✅ Good: Clear, documented code
/**
 * Encrypts data using AES-256 encryption
 * @param data - Data to encrypt
 * @param key - 256-bit encryption key
 * @returns Base64 encoded encrypted data
 */
function encryptAES(data: string, key: Buffer): string {
    const cipher = createCipher('aes-256-cbc', key);
    const encrypted = cipher.update(data, 'utf8', 'base64');
    return encrypted + cipher.final('base64');
}

// ❌ Bad: Unclear, undocumented
function enc(d, k) {
    return crypto.enc(d, k, 'aes');
}
```

#### Security First
```javascript
// ✅ Good: Secure practices
const sessionKey = crypto.randomBytes(32); // Cryptographically secure
storeInSession('key', sessionKey);  // Server-side storage

// ❌ Bad: Security issues
const sessionKey = Math.random().toString(); // NOT secure!
localStorage.setItem('key', sessionKey);  // Client-side = insecure
```

#### Error Handling
```javascript
// ✅ Good: Comprehensive error handling
try {
    const encrypted = encryptAES(data, sessionKey);
} catch (error) {
    if (error.code === 'KEY_LENGTH_INVALID') {
        throw new Error('Session key must be 32 bytes');
    }
    logger.error('Encryption failed', { error: error.message });
    throw new Error('Failed to encrypt data');
}

// ❌ Bad: Silent failures
try {
    const encrypted = encryptAES(data, sessionKey);
} catch (error) {
    // Nothing - error ignored!
}
```

### Example Implementation Template

Here's a minimal template for any language:

```pseudocode
// 1. Configuration
class emSignerConfig {
    authToken: string
    certificatePath: string
    gatewayUrl: string
}

// 2. Main Client
class emSignerClient {
    config: emSignerConfig

    function signDocument(request: SignRequest): SignResponse {
        // Step 1: Generate session key
        sessionKey = generateRandomBytes(32)
        storeInSession('sessionKey', sessionKey)

        // Step 2: Encrypt JSON data
        jsonString = serializeToJson(request)
        encryptedData = encryptAES(jsonString, sessionKey)
        parameter2 = base64Encode(encryptedData)

        // Step 3: Generate hash
        hash = sha256Hash(jsonString)

        // Step 4: Encrypt hash
        encryptedHash = encryptAES(hash, sessionKey)
        parameter3 = base64Encode(encryptedHash)

        // Step 5: Encrypt session key
        publicKey = loadCertificate(config.certificatePath)
        encryptedSessionKey = rsaEncrypt(sessionKey, publicKey)
        parameter1 = base64Encode(encryptedSessionKey)

        // Step 6: POST request
        response = httpPost(config.gatewayUrl, {
            Parameter1: parameter1,
            Parameter2: parameter2,
            Parameter3: parameter3
        })

        return response
    }

    function handleResponse(response: HttpResponse): SignResponse {
        // Step 7: Decrypt response
        sessionKey = retrieveFromSession('sessionKey')

        if (response.ReturnStatus === 'Success') {
            encryptedData = base64Decode(response.Returnvalue)
            signedDocument = decryptAES(encryptedData, sessionKey)
            return SignResponse.success(signedDocument)
        } else {
            return SignResponse.failure(response.ErrorMessage)
        }
    }
}

// 3. Usage Example
config = new emSignerConfig(
    authToken: "your-token",
    certificatePath: "./certificate.cer",
    gatewayUrl: "https://demogateway-core.emsigner.com/Secure/index"
)

client = new emSignerClient(config)

request = new SignRequest(
    Name: "John Doe",
    FileType: "PDF",
    File: base64EncodedPDF,
    SignatureMode: "1,2,3",
    ReferenceNumber: generateUniqueReference()
)

response = client.signDocument(request)

if (response.isSuccess) {
    saveFile(response.signedDocument, "signed.pdf")
} else {
    handleError(response.errorMessage)
}
```

## Documentation Guidelines

### README Template for Language Implementation

Each language implementation should have its own README:

```markdown
# eMudhra Signer Gateway - [Language Name]

## Requirements
- [Language] version X.X or higher
- Dependencies: list them

## Installation
```bash
# Installation steps
```

## Quick Start
```language
// Simple example
```

## Configuration
```language
// Configuration example
```

## Examples
- [Simple PDF Signing](./examples/simple-pdf-sign)
- [Advanced Features](./examples/advanced-features)

## Running Tests
```bash
# Test commands
```

## Documentation
- [Language-specific setup](./docs/SETUP.md)
- [API reference](./docs/API.md)

## Contributing
See main [CONTRIBUTING.md](../CONTRIBUTING.md)
```

### Documentation Best Practices

1. **Use Clear Language**: Assume the reader is new to the integration
2. **Provide Examples**: Code speaks louder than words
3. **Link References**: Link to relevant sections
4. **Keep Updated**: Update docs when code changes
5. **Use Diagrams**: Mermaid diagrams for flows
6. **Test Examples**: Ensure all code examples actually work

## Pull Request Process

### Before Submitting

1. **Test Your Code**
   - All tests pass
   - Examples run successfully
   - Tested with demo environment

2. **Update Documentation**
   - README includes your changes
   - Code comments are clear
   - Examples are updated

3. **Follow Code Style**
   - Consistent with existing code
   - Proper indentation
   - Meaningful variable names

4. **Security Check**
   - No hardcoded credentials
   - No sensitive data in logs
   - Secure random number generation

### PR Template

```markdown
## Description
Brief description of changes

## Type of Change
- [ ] New language implementation
- [ ] Bug fix
- [ ] Documentation update
- [ ] Feature enhancement

## Implementation Checklist
- [ ] Code follows style guidelines
- [ ] Tests added/updated
- [ ] Documentation updated
- [ ] Examples provided
- [ ] Tested with demo environment

## Testing
Describe testing performed:
- Tested with: [OS/Environment]
- Test scenarios: [List scenarios]
- Results: [Pass/Fail]

## Screenshots/Examples
If applicable, add screenshots or example output

## Additional Notes
Any additional information
```

### Review Process

1. **Automated Checks**: CI/CD will run tests
2. **Code Review**: Maintainers will review your code
3. **Discussion**: Address feedback and questions
4. **Approval**: Once approved, will be merged
5. **Recognition**: Contributors credited in README!

## Development Setup

### Fork and Clone

```bash
# Fork the repository on GitHub
# Then clone your fork
git clone https://github.com/YOUR-USERNAME/emsigner-gateway-integration.git
cd emsigner-gateway-integration
```

### Create a Branch

```bash
# Create feature branch
git checkout -b feature/python-implementation

# Or bug fix branch
git checkout -b fix/documentation-typo
```

### Make Changes

1. Write code
2. Add tests
3. Update documentation
4. Commit changes

```bash
git add .
git commit -m "feat: Add Python implementation"
```

### Push and Create PR

```bash
git push origin feature/python-implementation
```

Then create a Pull Request on GitHub.

## Commit Message Guidelines

Use conventional commits:

```
feat: Add Java implementation
fix: Correct AES encryption padding
docs: Update installation guide
test: Add integration tests
refactor: Simplify encryption logic
```

## Getting Help

Need help with your contribution?

- 💬 **Discussions**: Use GitHub Discussions for questions
- 🐛 **Issues**: Open an issue for problems
- 📧 **Email**: Contact maintainers directly
- 📖 **Docs**: Check [Integration Guide](./docs/INTEGRATION_GUIDE.md)

## Recognition

All contributors will be recognized in:
- README.md Contributors section
- Release notes
- Project documentation

## About This Demo Project

This is a demonstration project based on eMudhra's official documentation. Contributions help improve the educational value and accuracy of these examples for the developer community.

---

**Thank you for contributing!** 🙏

Your work helps developers worldwide integrate digital signatures more easily.
