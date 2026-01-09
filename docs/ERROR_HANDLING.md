# Error Handling Guide

Complete reference for error codes, messages, and troubleshooting the eMudhra Signer Gateway integration.

## Error Flow

```mermaid
graph TD
    A[Request Received] --> B{Valid AuthToken?}
    B -->|No| C[Error 104]
    B -->|Yes| D{Active Subscription?}
    D -->|No| E[Error 105]
    D -->|Yes| F{Valid Parameters?}
    F -->|No| G[Error 107]
    F -->|Yes| H{Decryption Success?}
    H -->|No| I[Error 109]
    H -->|Yes| J{Reference Unique?}
    J -->|No| K[Error 108]
    J -->|Yes| L[Process Request]
    L --> M{Signed Successfully?}
    M -->|Yes| N[Return Success]
    M -->|No| O[Return Error]
    M -->|Cancelled| P[Error 106]
```

## Error Code Reference

### Authentication & Authorization Errors

#### Error 104: Invalid Authtoken
**Message**: `Invalid Authtoken`

**Cause**:
- AuthToken is incorrect or malformed
- AuthToken has been deleted/deactivated
- AuthToken doesn't match the account

**Solution**:
```javascript
// 1. Verify AuthToken from eMudhra dashboard
// 2. Check for extra spaces or characters
// 3. Ensure proper URL encoding

// Correct format (URL encoded):
authToken = "cbFdZK9esvBzZQ1QynL7IjKb7t92K%2BB4SoEzVA%3D"

// Wrong:
authToken = "cbFdZK9esvBzZQ1QynL7IjKb7t92K+B4SoEzVA="  // Not encoded
```

**Prevention**:
- Store AuthToken in secure configuration
- Validate token format before use
- Log token validation failures (without exposing the token)

---

#### Error 105: Not Subscribed to VAS Item
**Message**: `You are not subscribed to this VAS item.`

**Cause**:
- Subscription has expired
- No active subscription for Signer Gateway
- Counters have been fully consumed

**Solution**:
1. Login to eMudhra dashboard
2. Check subscription status
3. Renew subscription or add counters

**Code Check**:
```javascript
// Before making request, check subscription validity
if (subscriptionExpired || countersRemaining === 0) {
    throw new Error("Please renew subscription or add counters");
}
```

---

### Request Validation Errors

#### Error 106: Cancelled by User
**Message**: `Cancelled by user`

**Cause**: User clicked cancel/back during the signing process

**Handling**:
```javascript
// This is user action, not an error
if (response.ErrorMessage === "Cancelled by user") {
    // Log for analytics
    logEvent("signature_cancelled", { referenceNumber });

    // Show user-friendly message
    displayMessage("Signature process was cancelled. Please try again.");

    // Optionally redirect to retry
    redirectTo("/retry-signature");
}
```

**Best Practice**:
- Don't count as technical failure
- Allow easy retry mechanism
- Track cancellation rate for UX improvements

---

#### Error 107: Invalid Parameters
**Message**: `Invalid parameters`

**Cause**:
- Required parameter is missing or empty
- Parameter format is incorrect
- Invalid enum value

**Common Issues**:

```javascript
// Missing required field
{
    "Name": "",  // ❌ Empty name
    "AuthToken": "...",
    "File": ""   // ❌ Missing file
}

// Invalid signature mode
{
    "SignatureMode": "99"  // ❌ Invalid mode
}

// Invalid SelectPage value
{
    "SelectPage": "RANDOM"  // ❌ Must be ALL, FIRST, LAST, etc.
}
```

**Solution**:
```javascript
// Validate before encryption
function validateRequest(request) {
    const required = ['Name', 'FileType', 'AuthToken', 'File',
                      'SignatureMode', 'ReferenceNumber'];

    for (const field of required) {
        if (!request[field] || request[field].trim() === '') {
            throw new Error(`Missing required field: ${field}`);
        }
    }

    // Validate signature mode
    const validModes = ['1', '2', '3', '8', '12', '14'];
    const modes = request.SignatureMode.split(',');
    for (const mode of modes) {
        if (!validModes.includes(mode.trim())) {
            throw new Error(`Invalid signature mode: ${mode}`);
        }
    }

    // Validate SelectPage
    const validPages = ['ALL', 'FIRST', 'LAST', 'EVEN', 'ODD',
                        'SPECIFY', 'PAGE LEVEL'];
    if (!validPages.includes(request.SelectPage)) {
        throw new Error(`Invalid SelectPage: ${request.SelectPage}`);
    }
}
```

---

#### Error 108: Reference Number Already Used
**Message**: `You cannot use reference number which is already used in previous transactions.`

**Cause**: ReferenceNumber is not unique - already used in a previous transaction

**Solution**:
```javascript
// Use timestamp-based unique reference
function generateUniqueReference() {
    const timestamp = Date.now();
    const random = Math.floor(Math.random() * 10000);
    return `REF${timestamp}${random}`;
}

// OR use UUID
import { v4 as uuidv4 } from 'uuid';
const referenceNumber = uuidv4();

// OR combine business ID with timestamp
const referenceNumber = `USER${userId}_${Date.now()}`;
```

**Best Practice**:
- Always generate new reference per transaction
- Never reuse old reference numbers
- Include timestamp for uniqueness
- Maximum 20 characters

---

### Encryption & Security Errors

#### Error 109: Invalid Request
**Message**: `Invalid Request`

**Cause**:
- Decryption failed on gateway side
- Data was corrupted during transmission
- Wrong encryption algorithm or key
- Man-in-the-middle attack detected

**Debugging**:
```javascript
// 1. Verify encryption algorithm
console.log("Algorithm: AES-256");
console.log("Mode: CBC or ECB");
console.log("Padding: PKCS7");

// 2. Verify session key generation
const sessionKey = generateRandomBytes(32); // Must be 32 bytes
console.log("Session key length:", sessionKey.length); // Should be 32

// 3. Verify RSA encryption
const certificate = loadCertificate("certificate.cer");
console.log("Certificate valid:", certificate.isValid());

// 4. Test encryption/decryption locally
const testData = "test";
const encrypted = aesEncrypt(testData, sessionKey);
const decrypted = aesDecrypt(encrypted, sessionKey);
console.assert(decrypted === testData, "Local encryption failed");
```

**Common Causes**:
```javascript
// ❌ Wrong: Using different keys
sessionKey1 = generateRandomKey();
encrypted = aesEncrypt(data, sessionKey1);
sessionKey2 = generateRandomKey();  // Wrong!
encryptedKey = rsaEncrypt(sessionKey2, publicKey);

// ✅ Correct: Use same session key
sessionKey = generateRandomKey();
encryptedData = aesEncrypt(data, sessionKey);
encryptedKey = rsaEncrypt(sessionKey, publicKey);
```

---

### Utility & File Errors

#### Error 110, 111, 112: emSigner Utility Issues
**Messages**:
- `emSigner application is required to digitally sign the documents using token-based signature.`

**Cause**:
- For **dSign** (crypto token signatures):
  - Error 110: Utility not installed
  - Error 111: Utility not running
  - Error 112: Port mismatch

**Solution**: These errors only apply to dSign with hardware tokens. Not applicable for eSign/eSignature.

**User Instructions**:
```
For dSign users:
1. Download emSigner utility from [link]
2. Install and run the application
3. Ensure port 8383 is accessible
4. Verify utility is running in system tray
```

---

#### Error 113: Outdated Utility
**Message**: `Please update the emSigner utility for new updates`

**Cause**: Using old version of emSigner client utility

**Solution**:
- Direct users to download latest version
- Check version compatibility
- Auto-update mechanism recommended

---

#### Error 114: Invalid File Type
**Message**: `eSignature is not applicable for XML and Data signing.`

**Cause**: Trying to use eSignature (mode 3) for XML or DATA files

**Solution**:
```javascript
// Validate signature mode against file type
function validateSignatureModeForFileType(fileType, signatureMode) {
    const modes = signatureMode.split(',');

    if ((fileType === 'XML' || fileType === 'DATA') && modes.includes('3')) {
        throw new Error('eSignature not supported for XML/DATA. Use dSign or eSign.');
    }
}

// Correct combinations:
// PDF: All modes (1,2,3,8,12,14)
// XML/DATA: Only 1,2,8,12,14 (NOT 3)
```

---

#### Error 115: Invalid Image Format
**Message**: `Only .jpg,.jpeg and .png files can be set as Signature Image.`

**Cause**: Uploading unsupported image format for signature

**Allowed Formats**:
- `.jpg`
- `.jpeg`
- `.png`

**Validation**:
```javascript
function validateSignatureImage(file) {
    const allowedTypes = ['image/jpeg', 'image/png'];
    const allowedExtensions = ['.jpg', '.jpeg', '.png'];

    const extension = file.name.toLowerCase().substring(file.name.lastIndexOf('.'));

    if (!allowedTypes.includes(file.type) ||
        !allowedExtensions.includes(extension)) {
        throw new Error('Only JPG, JPEG, and PNG formats allowed');
    }
}
```

---

#### Error 116: Invalid Image Size
**Message**: `You can upload maximum of 200KB and minimum of 100KB file size.`

**Cause**: Signature image file size is outside allowed range

**Requirements**:
- Minimum: 100 KB
- Maximum: 200 KB

**Validation & Optimization**:
```javascript
function validateAndOptimizeImage(file) {
    const sizeInKB = file.size / 1024;

    if (sizeInKB < 100) {
        throw new Error('Image too small. Minimum 100KB required.');
    }

    if (sizeInKB > 200) {
        // Option 1: Reject
        throw new Error('Image too large. Maximum 200KB allowed.');

        // Option 2: Auto-compress (recommended)
        return compressImage(file, 200); // Compress to max 200KB
    }

    return file;
}

// Image compression example
async function compressImage(file, maxSizeKB) {
    // Use canvas or image compression library
    // Return compressed image within size limit
}
```

---

#### Error 117: eSignature Pad Not Connected
**Message**: `Please connect the eSignature pad to sign and capture the signature image`

**Cause**:
- `EnableeSignaturePad: true` but hardware not connected
- Only for Topaz signature pad integration

**Solution**:
```javascript
// Check before enabling option
if (signaturePadAvailable) {
    request.EnableeSignaturePad = true;
} else {
    request.EnableeSignaturePad = false;
    // Enable other options
    request.EnableDrawSignature = true;
    request.Enableuploadsignature = true;
}
```

---

### API-Specific Errors

#### Error 201: Invalid API Parameters
**Message**: `Invalid parameters`

**Context**: Transaction Status API or Signed Data Request API

**Cause**:
- Missing AuthToken, TransactionNumber, or ReferenceNumber
- Parameters not URL encoded
- Empty parameters

**Solution**:
```javascript
// Transaction Status API
const params = new URLSearchParams({
    Authtoken: encodeURIComponent(authToken),
    Transactionnumber: transactionNumber,
    Referencenumber: referenceNumber
});

const url = `https://demogateway-core.emsigner.com/api/TransactionStatusRequest?${params}`;

// Validate before calling
if (!authToken || !transactionNumber || !referenceNumber) {
    throw new Error('All parameters required for status check');
}
```

---

#### Error 202: Invalid Operation
**Message**: `Invalid Operation`

**Cause**: Invalid API method or endpoint

**Solution**: Verify API endpoint and HTTP method
```
Transaction Status: GET /api/TransactionStatusRequest
Signed Data Request: GET /api/SignedDataRequest
```

---

#### Error 204: Invalid API Authtoken
**Message**: `Invalid Authtoken` (API-specific)

**Cause**: AuthToken not properly URL encoded for API call

**Solution**:
```javascript
// Wrong
const url = `https://.../api?Authtoken=${authToken}`;

// Correct
const encodedToken = encodeURIComponent(authToken);
const url = `https://.../api?Authtoken=${encodedToken}`;

// Example
// Original: cbFdZK+B4SoEzVA=
// Encoded:  cbFdZK%2BB4SoEzVA%3D
```

---

#### Error 207: No Signed Data Found
**Message**: `No signed data found`

**Cause**:
- Transaction not completed
- `Storetodb` was set to `false`
- Trying to retrieve data after 48 hours
- Invalid transaction/reference number

**Prevention**:
```javascript
// Set Storetodb to true if you need to retrieve later
request.Storetodb = true;

// Check status before requesting data
const status = await getTransactionStatus(txnNumber, refNumber);
if (status === 'Completed') {
    const signedData = await getSignedData(txnNumber, refNumber);
} else {
    console.log('Transaction not completed yet');
}

// Note: Data available for 48 hours only
```

---

## Error Response Structure

### Gateway Response
```json
{
    "ReturnStatus": "Failure",
    "ErrorMessage": "Invalid Authtoken",
    "Returnvalue": "",
    "Transactionnumber": "",
    "Referencenumber": "REF123"
}
```

### API Response
```json
{
    "IsSuccess": false,
    "Messages": ["Invalid parameters"],
    "Value": null,
    "ErrorMessage": ["Authtoken is required"]
}
```

## Debugging Checklist

### Pre-Request Validation
```javascript
const debugChecklist = {
    // 1. Configuration
    authToken: "✓ Valid and active",
    certificate: "✓ File exists and is valid X.509",
    gatewayUrl: "✓ Correct environment URL",

    // 2. Request Data
    requiredFields: "✓ All mandatory fields present",
    referenceNumber: "✓ Unique and <= 20 chars",
    fileEncoding: "✓ Valid Base64 string",
    signatureMode: "✓ Valid mode values",

    // 3. Encryption
    sessionKeyLength: "✓ 32 bytes (256 bits)",
    aesAlgorithm: "✓ AES-256, CBC/ECB, PKCS7",
    rsaAlgorithm: "✓ RSA with PKCS1 padding",
    hashAlgorithm: "✓ SHA-256",

    // 4. Encoding
    parameter1: "✓ Base64 encoded RSA result",
    parameter2: "✓ Base64 encoded AES result",
    parameter3: "✓ Base64 encoded AES result",
};
```

### Post-Error Analysis
```javascript
function analyzeError(errorMessage, errorCode) {
    console.log("Error Analysis:");
    console.log("Code:", errorCode);
    console.log("Message:", errorMessage);

    // Log relevant context (without sensitive data)
    console.log("FileType:", request.FileType);
    console.log("SignatureMode:", request.SignatureMode);
    console.log("ReferenceNumber:", request.ReferenceNumber);

    // Check common issues
    if (errorCode === 109) {
        console.log("Verify encryption implementation");
        runEncryptionTest();
    }

    if (errorCode === 107) {
        console.log("Validate request parameters");
        validateAllParameters();
    }
}
```

## Best Practices

### Error Logging
```javascript
// ✅ Good: Log without exposing sensitive data
logger.error({
    error: "Signature failed",
    errorCode: 104,
    referenceNumber: "REF123",
    timestamp: new Date().toISOString()
    // Don't log: AuthToken, session keys, encrypted data
});

// ❌ Bad: Exposing sensitive information
logger.error({
    error: "Failed",
    authToken: authToken,  // NEVER!
    sessionKey: sessionKey  // NEVER!
});
```

### User-Friendly Messages
```javascript
const userMessages = {
    104: "Authentication failed. Please contact support.",
    105: "Your subscription has expired. Please renew to continue.",
    106: "Signature cancelled. Click 'Sign Again' to retry.",
    107: "Invalid request. Please try again or contact support.",
    108: "This document has already been processed.",
    109: "Security validation failed. Please try again."
};

function displayError(errorCode) {
    const message = userMessages[errorCode] || "An error occurred. Please try again.";
    showNotification(message, 'error');
}
```

### Retry Logic
```javascript
async function signDocumentWithRetry(request, maxRetries = 3) {
    for (let attempt = 1; attempt <= maxRetries; attempt++) {
        try {
            return await signDocument(request);
        } catch (error) {
            // Don't retry on user errors or auth errors
            const noRetryErrors = [104, 105, 106, 108];
            if (noRetryErrors.includes(error.code)) {
                throw error;
            }

            if (attempt === maxRetries) {
                throw new Error(`Failed after ${maxRetries} attempts: ${error.message}`);
            }

            // Exponential backoff
            await sleep(Math.pow(2, attempt) * 1000);
        }
    }
}
```

---

## Getting Help

If you encounter an error not listed here:

1. **Check Integration**: Verify your implementation against the [Integration Guide](./INTEGRATION_GUIDE.md)
2. **Test Environment**: Try with demo environment first
3. **Contact Support**: Reach out to eMudhra support with:
   - Error code and message
   - Reference number
   - Transaction number (if available)
   - FileType and SignatureMode used
   - Approximate timestamp

**Support Channels**:
- eMudhra Support Portal: [www.emudhra.com](https://www.emudhra.com)
- GitHub Issues: [Report an issue](https://github.com/yourusername/emsigner-gateway-integration/issues)

---

**Next**: [Security Best Practices](./SECURITY.md)
