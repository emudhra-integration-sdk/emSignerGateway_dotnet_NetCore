# eMudhra Signer Gateway - Integration Guide

This comprehensive guide explains the complete integration process for eMudhra's Signer Gateway Service in a language-agnostic manner.

## Table of Contents
- [Overview](#overview)
- [Prerequisites](#prerequisites)
- [Integration Flow](#integration-flow)
- [Detailed Steps](#detailed-steps)
- [Request Parameters](#request-parameters)
- [Response Handling](#response-handling)
- [Code Examples](#code-examples)

## Overview

### ESGS Data Flow

```mermaid
graph TB
    A[Enterprise/SME Application] -->|1. Submit Document| B[Generate Encrypted Data]
    B -->|Session Key, Data, Hash| C[HTTPS POST to ESGS]
    C --> D[eMudhra Signer Gateway]
    D -->|Authenticate & Authorize| E{Valid Request?}
    E -->|No| F[Return Error]
    E -->|Yes| G[Display Signing Interface]
    G -->|User Signs| H[Generate Signed Document]
    H -->|Encrypt with Session Key| I[Return Response]
    I --> A
    F --> A
```

### Security Architecture

```mermaid
graph LR
    A[Plain Text Data] -->|AES-256| B[Encrypted Data]
    C[Session Key] -->|RSA Public Key| D[Encrypted Session Key]
    E[Data Hash] -->|AES-256| F[Encrypted Hash]

    B --> G[Parameter2]
    D --> H[Parameter1]
    F --> I[Parameter3]

    G --> J[HTTPS POST]
    H --> J
    I --> J
```

## Prerequisites

### 1. Create eMudhra Account
1. Visit [www.emsigner.com](https://www.emsigner.com)
2. Navigate to **Plans & Pricing** → **Signer Gateway**
3. Click **Buy Now** and complete registration
4. Purchase required signature counters
5. Receive credentials via email

### 2. Generate AuthToken
1. Login to your eMudhra dashboard
2. Navigate to **Manage AuthToken** in the left panel
3. Click **Generate AuthToken**
4. Copy and securely store the token
5. **Important**: Never share your AuthToken or commit it to version control

### 3. Download Public Certificate
Download the encryption certificate (`certificate.cer`) provided by eMudhra for encrypting session keys.

## Integration Flow

### Complete 7-Step Process

```mermaid
sequenceDiagram
    autonumber
    participant App as Your Application
    participant Crypto as Crypto Module
    participant ESGS as eMudhra Gateway
    participant User as End User

    App->>Crypto: Generate Random Session Key (256-bit AES)
    Crypto-->>App: sessionKey

    App->>App: Prepare JSON with all parameters
    App->>Crypto: Encrypt JSON with sessionKey
    Crypto-->>App: encryptedData (Parameter2)

    App->>Crypto: Generate SHA256 hash of JSON
    Crypto-->>App: dataHash

    App->>Crypto: Encrypt hash with sessionKey
    Crypto-->>App: encryptedHash (Parameter3)

    App->>Crypto: Encrypt sessionKey with RSA Public Key
    Crypto-->>App: encryptedSessionKey (Parameter1)

    App->>ESGS: POST (Parameter1, Parameter2, Parameter3)
    ESGS->>ESGS: Decrypt & Validate
    ESGS->>User: Display Signing Interface
    User->>ESGS: Complete Signature Process
    ESGS->>App: Return Encrypted Signed Document

    App->>Crypto: Decrypt response with sessionKey
    Crypto-->>App: signedDocument
    App->>User: Download Signed Document
```

## Detailed Steps

### Step 1: Generate Unique Session Key

Generate a **new random 256-bit AES key** for each transaction.

**Why**: Each transaction must have a unique encryption key for security.

**Implementation Concept** (Language Agnostic):
```
sessionKey = generateRandomBytes(32)  // 256 bits = 32 bytes
storeInSession("sessionKey", sessionKey)  // Store for decryption later
```

**Encryption Specifications**:
- Algorithm: AES
- Key Size: 256 bits
- Mode: CBC or ECB
- Padding: PKCS7

---

### Step 2: Create and Encrypt JSON Data

#### 2.1 Prepare JSON Request

Create a JSON object with all required parameters:

```json
{
  "Name": "John Doe",
  "FileType": "PDF",
  "AuthToken": "your-auth-token-here",
  "File": "base64-encoded-document",
  "SignatureMode": "1,2,3",
  "SelectPage": "ALL",
  "SignaturePosition": "Bottom-Right",
  "PageNumber": "",
  "PreviewRequired": true,
  "PagelevelCoordinates": "",
  "CustomizeCoordinates": "",
  "SUrl": "/Success",
  "FUrl": "/Error",
  "CUrl": "/Cancel",
  "ReferenceNumber": "unique-reference-12345",
  "Enableuploadsignature": true,
  "Enablefontsignature": true,
  "EnableDrawSignature": true,
  "EnableeSignaturePad": false,
  "IsCompressed": false,
  "IsCosign": false,
  "Storetodb": false,
  "IsGSTN": false,
  "IsGSTN3B": false,
  "IsCustomized": false,
  "AuthenticationMode": 1,
  "EnableInitials": false
}
```

#### 2.2 Encrypt JSON Data

```mermaid
graph LR
    A[JSON Object] -->|Convert to String| B[JSON String]
    B -->|Convert to Bytes| C[Byte Array]
    C -->|AES-256 Encrypt| D[Encrypted Bytes]
    D -->|Base64 Encode| E[Parameter2]
```

**Pseudocode**:
```
jsonString = serializeToJson(requestObject)
jsonBytes = convertStringToBytes(jsonString)
encryptedBytes = aesEncrypt(jsonBytes, sessionKey)
parameter2 = base64Encode(encryptedBytes)
```

---

### Step 3: Generate Hash of Data

Generate a **SHA-256 hash** of the JSON string for integrity verification.

```mermaid
graph LR
    A[JSON String] -->|SHA-256 Hash| B[Hash Bytes]
    B -->|Base64 Encode| C[Hash String]
```

**Pseudocode**:
```
jsonString = serializeToJson(requestObject)
hashBytes = sha256Hash(jsonString)
hashString = base64Encode(hashBytes)
```

**Why**: The gateway verifies this hash to ensure data wasn't tampered with during transmission.

---

### Step 4: Encrypt Generated Hash

Encrypt the hash using the same **session key**.

```mermaid
graph LR
    A[Hash Bytes] -->|AES-256 Encrypt| B[Encrypted Hash]
    B -->|Base64 Encode| C[Parameter3]
```

**Pseudocode**:
```
hashBytes = fromBase64(hashString)
encryptedHashBytes = aesEncrypt(hashBytes, sessionKey)
parameter3 = base64Encode(encryptedHashBytes)
```

---

### Step 5: Encrypt Session Key with RSA

Encrypt the **session key** using eMudhra's **public certificate**.

```mermaid
graph LR
    A[Session Key] -->|Load Public Certificate| B[X.509 Certificate]
    B -->|Extract Public Key| C[RSA Public Key]
    A -->|RSA Encrypt| D[Encrypted Session Key]
    D -->|Base64 Encode| E[Parameter1]
```

**Pseudocode**:
```
certificate = loadCertificate("certificate.cer")
publicKey = extractPublicKey(certificate)
encryptedSessionKey = rsaEncrypt(sessionKey, publicKey)
parameter1 = base64Encode(encryptedSessionKey)
```

**Specifications**:
- Algorithm: RSA
- Padding: PKCS1
- Public Key: From eMudhra's certificate

---

### Step 6: HTTPS POST Request

Send the three parameters to eMudhra Gateway.

```mermaid
graph TB
    A[Parameter1<br/>Encrypted Session Key] --> D[HTTPS POST]
    B[Parameter2<br/>Encrypted JSON Data] --> D
    C[Parameter3<br/>Encrypted Hash] --> D

    D -->|Gateway URL| E[eMudhra Signer Gateway]

    E -->|Decrypt Parameters| F[Validation]
    F -->|Success| G[Show Signing Interface]
    F -->|Failed| H[Return Error]
```

**Request Format**:
```http
POST https://demogateway-core.emsigner.com/Secure/index
Content-Type: application/x-www-form-urlencoded

Parameter1=<base64-encrypted-session-key>
&Parameter2=<base64-encrypted-data>
&Parameter3=<base64-encrypted-hash>
```

**Gateway validates**:
1. Decrypt session key with private key
2. Decrypt data and hash with session key
3. Verify hash matches the data
4. Check AuthToken validity
5. Verify subscription and counter availability

---

### Step 7: Decrypt Response

After successful signing, decrypt the response.

```mermaid
graph LR
    A[Returnvalue<br/>Encrypted Signed Doc] -->|Retrieve Session Key| B[Session Key]
    A -->|AES-256 Decrypt| C[Signed Document]
    C -->|Base64 Decode| D[PDF/XML/Data]
    D --> E[Download to User]
```

**Response Parameters**:
- `ReturnStatus`: "Success" or "Failure"
- `Returnvalue`: Encrypted signed document (if successful)
- `Transactionnumber`: Unique transaction ID
- `Referencenumber`: Your reference number
- `ErrorMessage`: Error details (if failed)

**Pseudocode**:
```
sessionKey = retrieveFromSession("sessionKey")
encryptedResponse = request.form["Returnvalue"]
encryptedBytes = base64Decode(encryptedResponse)
signedDocumentBytes = aesDecrypt(encryptedBytes, sessionKey)
signedDocument = base64Encode(signedDocumentBytes)
```

## Request Parameters

### Mandatory Parameters

| Parameter | Type | Description | Example |
|-----------|------|-------------|---------|
| `Name` | String | Signer name | "John Doe" |
| `FileType` | String | PDF, XML, DATA, HASH | "PDF" |
| `AuthToken` | String | Your unique auth token | "cb...VA%3D" |
| `File` | String | Base64 encoded document | "JVBERi0..." |
| `SignatureMode` | String | Comma-separated modes | "1,2,3" |
| `SelectPage` | String | ALL, FIRST, LAST, EVEN, ODD, SPECIFY | "ALL" |
| `SignaturePosition` | String | Position on page | "Bottom-Right" |
| `ReferenceNumber` | String | Unique reference (max 20 chars) | "REF20240109..." |
| `SUrl` | String | Success callback URL | "/Success" |
| `FUrl` | String | Failure callback URL | "/Error" |
| `CUrl` | String | Cancel callback URL | "/Cancel" |

### Signature Mode Values

| Value | Type | Description |
|-------|------|-------------|
| 1 | dSign | Digital signature with crypto token |
| 2 | eSign v3 | eMudhra KYC-based signing |
| 3 | eSignature | International electronic signature |
| 8 | eSign v2.1 | Aadhaar-based (India only) |
| 12 | Hash Signing | Sign document hashes |
| 14 | eIDAS | European digital signature |

**Example**: `"1,2,3"` enables dSign, eSign v3, and eSignature options.

### Signature Position Options

| Value | Description |
|-------|-------------|
| Top-Left | Upper left corner |
| Top-Center | Top center |
| Top-Right | Upper right corner |
| Middle-Left | Middle left |
| Middle-Center | Center of page |
| Middle-Right | Middle right |
| Bottom-Left | Bottom left corner |
| Bottom-Center | Bottom center |
| Bottom-Right | Bottom right corner |
| Customize | Custom coordinates |

### Authentication Mode

| Value | Method | Description |
|-------|--------|-------------|
| 1 | OTP | One-time password |
| 2 | Biometric | Fingerprint authentication |
| 3 | Iris | Iris scan |
| 4 | Face | Facial recognition (mobile) |

## Response Handling

### Success Response

```json
{
  "ReturnStatus": "Success",
  "Returnvalue": "encrypted-signed-document-base64",
  "Transactionnumber": "ESG20240109123456789",
  "Referencenumber": "REF20240109...",
  "ErrorMessage": ""
}
```

### Failure Response

```json
{
  "ReturnStatus": "Failure",
  "Returnvalue": "",
  "Transactionnumber": "",
  "Referencenumber": "REF20240109...",
  "ErrorMessage": "Invalid Authtoken"
}
```

## Code Examples

### Encryption Examples (Conceptual)

#### AES Encryption
```pseudocode
function encryptAES(data: bytes, key: bytes) -> bytes:
    cipher = createAESCipher()
    cipher.mode = CBC
    cipher.padding = PKCS7
    cipher.keySize = 256
    cipher.init(ENCRYPT_MODE, key)
    return cipher.doFinal(data)
```

#### AES Decryption
```pseudocode
function decryptAES(encryptedData: bytes, key: bytes) -> bytes:
    cipher = createAESCipher()
    cipher.mode = CBC
    cipher.padding = PKCS7
    cipher.keySize = 256
    cipher.init(DECRYPT_MODE, key)
    return cipher.doFinal(encryptedData)
```

#### RSA Encryption
```pseudocode
function encryptRSA(data: bytes, certificatePath: string) -> bytes:
    certificate = loadX509Certificate(certificatePath)
    publicKey = certificate.getPublicKey()
    cipher = createRSACipher()
    cipher.padding = PKCS1
    cipher.init(ENCRYPT_MODE, publicKey)
    return cipher.doFinal(data)
```

#### SHA-256 Hash
```pseudocode
function generateSHA256(data: string) -> bytes:
    messageDigest = createSHA256Digest()
    dataBytes = convertToBytes(data)
    return messageDigest.digest(dataBytes)
```

## File Compression (Optional)

For large files, you can compress before encoding:

```mermaid
graph LR
    A[PDF/XML/Data] -->|7-Zip Compress| B[Compressed File]
    B -->|Base64 Encode| C[Compressed String]
    C -->|Set IsCompressed flag| D[Include in JSON]
```

**Benefits**:
- XML/DATA: High compression ratio
- PDF: ~10% reduction (varies by size)

## Best Practices

### Security
1. ✅ **Never hardcode** AuthToken or certificates in source code
2. ✅ **Use environment variables** or secure configuration management
3. ✅ **Generate new session key** for every transaction
4. ✅ **Store session keys securely** in server-side session/memory only
5. ✅ **Clear session data** after transaction completion
6. ✅ **Use HTTPS** for all communications
7. ✅ **Validate** all response parameters before processing

### Performance
1. ✅ **Compress large files** (>1MB) before encoding
2. ✅ **Reuse** encryption cipher instances where possible
3. ✅ **Cache** the public certificate instead of loading repeatedly
4. ✅ **Use async/await** patterns for HTTP requests

### Error Handling
1. ✅ **Validate** all required parameters before encryption
2. ✅ **Check** certificate validity before encryption
3. ✅ **Handle** network timeouts gracefully
4. ✅ **Log** errors without exposing sensitive data
5. ✅ **Provide** user-friendly error messages

### Testing
1. ✅ **Use demo/test environment** for development
2. ✅ **Test all signature modes** your application supports
3. ✅ **Validate** with different document sizes
4. ✅ **Test** error scenarios (invalid token, expired subscription, etc.)
5. ✅ **Verify** signed documents with validation tools

## Common Pitfalls

### ❌ Don't
- Use the same session key for multiple transactions
- Store session keys in cookies or client-side
- Commit AuthTokens to version control
- Skip hash verification
- Use HTTP (must be HTTPS)
- Reuse reference numbers

### ✅ Do
- Generate fresh session key per transaction
- Store session keys server-side only
- Use environment variables for credentials
- Verify hash matches on response
- Use HTTPS exclusively
- Generate unique reference numbers (timestamp-based recommended)

## Next Steps

- **[API Reference](./API_REFERENCE.md)** - Detailed API documentation
- **[Error Handling](./ERROR_HANDLING.md)** - Complete error code reference
- **[Security Guide](./SECURITY.md)** - Advanced security considerations
- **[Examples](../examples/)** - Language-specific implementations

---

**Need Help?** Check the [FAQ](./FAQ.md) or [open an issue](https://github.com/yourusername/emsigner-gateway-integration/issues).
