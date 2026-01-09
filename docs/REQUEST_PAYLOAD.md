# Request Payload Structure

Complete reference for the JSON request payload structure used in eMudhra Signer Gateway integration.

## 📋 Table of Contents
- [Complete JSON Structure](#complete-json-structure)
- [Field Descriptions](#field-descriptions)
- [Request Examples](#request-examples)
- [Validation Rules](#validation-rules)
- [Best Practices](#best-practices)

## Complete JSON Structure

```json
{
  "Name": "string",
  "FileType": "PDF | XML | DATA | HASH",
  "SignatureMode": "1,2,3,8,12,14",
  "AuthenticationMode": 1,
  "SelectPage": "ALL | FIRST | LAST | EVEN | ODD | SPECIFY | PAGE LEVEL",
  "SignaturePosition": "Top-Left | Top-Center | Top-Right | Middle-Left | Middle-Center | Middle-Right | Bottom-Left | Bottom-Center | Bottom-Right | Customize",
  "PagelevelCoordinates": "string",
  "AuthToken": "string",
  "File": "base64_encoded_string",
  "PageNumber": "string",
  "PreviewRequired": boolean,
  "CustomizeCoordinates": "string",
  "SUrl": "string",
  "FUrl": "string",
  "CUrl": "string",
  "ReferenceNumber": "string",
  "Enableuploadsignature": boolean,
  "Enablefontsignature": boolean,
  "EnableDrawSignature": boolean,
  "EnableeSignaturePad": boolean,
  "IsCompressed": boolean,
  "IsCosign": boolean,
  "Storetodb": boolean,
  "IsGSTN": boolean,
  "IsGSTN3B": boolean,
  "IsCustomized": boolean,
  "eSign_SignerId": "string",
  "TransactionNumber": "string",
  "EnableInitials": boolean,
  "IsInitialsCustomized": boolean,
  "SelectInitialsPage": "string",
  "InitialsPosition": "string",
  "InitialsCustomizeCoordinates": "string",
  "InitialsPagelevelCordinates": "string",
  "InitialsPageNumbers": "string",
  "ValidateAllPlaceholders": boolean,
  "Searchtext": "string",
  "Anchor": "Top | Middle | Bottom",
  "InitialSearchtext": "string",
  "InitialsAnchor": "Top | Middle | Bottom",
  "Reason": "string",
  "Location": "string",
  "DynamicContent": "base64_encoded_string",
  "EnableFetchSignerInfo": boolean,
  "EnableViewDocumentLink": boolean
}
```

## Field Descriptions

### 🔐 Authentication & Identity

#### **Name** (Mandatory)
- **Type**: String
- **Description**: Name of the signatory displayed along with the signature
- **Example**: `"John Doe"`
- **Validation**: Non-empty string

#### **AuthToken** (Mandatory)
- **Type**: String
- **Description**: Unique authentication token from eMudhra dashboard
- **Example**: `"e29598c3-d2a7-4785-965a-cfd583f3d0a5"`
- **Validation**: Valid UUID or auth token format
- **Security**: Never hardcode or commit to version control

#### **ReferenceNumber** (Mandatory)
- **Type**: String
- **Description**: Unique identifier for this transaction (max 20 chars)
- **Example**: `"REF20240109153045123"`
- **Validation**: Unique, never reused, max 20 characters
- **Best Practice**: Use timestamp-based generation

```javascript
// Good reference number generation
const timestamp = Date.now();
const random = Math.floor(Math.random() * 10000);
const referenceNumber = `REF${timestamp}${random}`.substring(0, 20);
```

---

### 📄 Document Configuration

#### **FileType** (Mandatory)
- **Type**: String
- **Options**:
  - `"PDF"` - PDF documents
  - `"XML"` - XML files
  - `"DATA"` - Plain text/data files
  - `"HASH"` - Hash-based signing
- **Example**: `"PDF"`
- **Note**: Different FileTypes support different SignatureModes

#### **File** (Mandatory)
- **Type**: String (Base64 encoded)
- **Description**: Base64 encoded document content
- **Example**: `"JVBERi0xLjQKJeLjz9MKMyAwIG9iago8PC9UeXBlL..."`
- **Size Limits**:
  - Recommended: < 10 MB
  - Larger files: Use compression (`IsCompressed: true`)

```csharp
// Converting file to Base64
byte[] fileBytes = File.ReadAllBytes("document.pdf");
string base64File = Convert.ToBase64String(fileBytes);
```

#### **IsCompressed** (Optional)
- **Type**: Boolean
- **Default**: `false`
- **Description**: Set to `true` if file is compressed using 7zip
- **When to use**: Files > 1 MB
- **Compression ratio**:
  - XML/DATA: High (70-90%)
  - PDF: Moderate (10-30%)

---

### ✍️ Signature Configuration

#### **SignatureMode** (Mandatory)
- **Type**: String (comma-separated)
- **Description**: Signature types to enable
- **Options**:
  - `"1"` - dSign (Digital signature with crypto token)
  - `"2"` - eSign v3 (eMudhra KYC-based)
  - `"3"` - eSignature (International)
  - `"8"` - eSign v2.1 (Aadhaar-based, India only)
  - `"12"` - Hash signing
  - `"14"` - eIDAS (European)
- **Example**: `"1,2,3"` (enables dSign, eSign v3, and eSignature)
- **Multiple modes**: User can choose from enabled options

```mermaid
graph LR
    A[SignatureMode: "1,2,3"] --> B{User Choice}
    B --> C[dSign with Token]
    B --> D[eSign v3 KYC]
    B --> E[eSignature Draw]
```

#### **AuthenticationMode** (Mandatory)
- **Type**: Integer
- **Options**:
  - `1` - OTP (One Time Password)
  - `2` - Biometric (Fingerprint)
  - `3` - Iris scan
  - `4` - Face recognition (mobile only)
- **Example**: `1`
- **Default**: OTP for most use cases

---

### 📍 Signature Placement

#### **SelectPage** (Mandatory)
- **Type**: String
- **Options**:
  - `"ALL"` - Signature on all pages
  - `"FIRST"` - First page only
  - `"LAST"` - Last page only
  - `"EVEN"` - All even pages (2, 4, 6, ...)
  - `"ODD"` - All odd pages (1, 3, 5, ...)
  - `"SPECIFY"` - Specific pages (requires `PageNumber`)
  - `"PAGE LEVEL"` - Page-level coordinates (requires `PagelevelCoordinates`)

#### **PageNumber** (Conditional)
- **Type**: String (comma-separated)
- **Required when**: `SelectPage = "SPECIFY"`
- **Example**: `"1,3,5"` (sign on pages 1, 3, and 5)
- **Format**: Page numbers separated by commas

#### **SignaturePosition** (Mandatory)
- **Type**: String
- **Options**:
  - `"Top-Left"`, `"Top-Center"`, `"Top-Right"`
  - `"Middle-Left"`, `"Middle-Center"`, `"Middle-Right"`
  - `"Bottom-Left"`, `"Bottom-Center"`, `"Bottom-Right"`
  - `"Customize"` (requires `CustomizeCoordinates`)

#### **CustomizeCoordinates** (Conditional)
- **Type**: String
- **Required when**: `SignaturePosition = "Customize"`
- **Format**: `"left,top,width,height"`
- **Example**: `"7,10,60,120"`
- **Units**: Points (1/72 inch)

#### **PagelevelCoordinates** (Conditional)
- **Type**: String
- **Required when**: `SelectPage = "PAGE LEVEL"`
- **Format**: `"page,left,top,width,height;page,left,top,width,height"`
- **Example**: `"1,7,10,60,120;3,45,20,60,120"`
- **Description**: Different coordinates for different pages

```
Page Level Coordinates Format:
page1,left,top,width,height;page2,left,top,width,height

Example for 2 pages:
"1,10,10,100,50;2,10,200,100,50"
  │  │  │  │  │   │ │  │   │   │
  │  │  │  │  │   │ │  │   │   └─ Height on page 2
  │  │  │  │  │   │ │  │   └───── Width on page 2
  │  │  │  │  │   │ │  └───────── Top on page 2
  │  │  │  │  │   │ └──────────── Left on page 2
  │  │  │  │  │   └─────────────── Page 2
  │  │  │  │  └─────────────────── Height on page 1
  │  │  │  └────────────────────── Width on page 1
  │  │  └───────────────────────── Top on page 1
  │  └──────────────────────────── Left on page 1
  └─────────────────────────────── Page 1
```

---

### 🎨 Signature Appearance

#### **Enableuploadsignature** (Mandatory for eSignature)
- **Type**: Boolean
- **Default**: `false`
- **Description**: Allow users to upload signature image
- **Image Requirements**:
  - Formats: JPG, JPEG, PNG only
  - Size: 100 KB - 200 KB
  - Resolution: Clear and readable

#### **Enablefontsignature** (Mandatory for eSignature)
- **Type**: Boolean
- **Default**: `false`
- **Description**: Allow users to choose font-based signatures
- **Note**: Multiple font styles available in gateway

#### **EnableDrawSignature** (Mandatory for eSignature)
- **Type**: Boolean
- **Default**: `false`
- **Description**: Allow users to draw signature with mouse/stylus
- **Platform**: Works on desktop and mobile

#### **EnableeSignaturePad** (Optional)
- **Type**: Boolean
- **Default**: `false`
- **Description**: Enable Topaz signature pad hardware
- **Hardware**: Topaz signature pads only
- **Use case**: For physical signature capture

**⚠️ Important**: For eSignature mode, at least ONE of the above options must be `true`.

---

### 🔄 Callback URLs

#### **SUrl** (Mandatory)
- **Type**: String
- **Description**: Success callback URL
- **Example**: `"/emSigner/emSignerResponse"` or full URL
- **Usage**: Redirected here after successful signing

#### **FUrl** (Mandatory)
- **Type**: String
- **Description**: Failure callback URL
- **Example**: `"/Error"`
- **Usage**: Redirected here on signing failure

#### **CUrl** (Mandatory)
- **Type**: String
- **Description**: Cancel callback URL
- **Example**: `"/Cancel"`
- **Usage**: Redirected here if user cancels

```mermaid
graph TB
    A[User Signs Document] --> B{Result?}
    B -->|Success| C[Redirect to SUrl]
    B -->|Failure| D[Redirect to FUrl]
    B -->|Cancelled| E[Redirect to CUrl]
```

---

### 🎛️ Advanced Options

#### **PreviewRequired** (Mandatory)
- **Type**: Boolean
- **Default**: `false`
- **Description**: Show document preview before signing
- **Note**: Not applicable for dSign mode
- **When to use**: For user verification before signing

#### **IsCosign** (Mandatory)
- **Type**: Boolean
- **Default**: `false`
- **Description**: Allow multiple signatories to sign the document
- **Security**: Set to `false` for final signatory to prevent further signing
- **Workflow Example**:
  ```
  Signer 1: IsCosign = true  → Document can be signed again
  Signer 2: IsCosign = true  → Document can be signed again
  Signer 3: IsCosign = false → Document locked, no more signing
  ```

#### **Storetodb** (Mandatory)
- **Type**: Boolean
- **Default**: `false`
- **Description**: Store signed data on eMudhra servers for 48 hours
- **When to use**: If you need to retrieve signed data via API later
- **Duration**: Data available for 48 hours only
- **Privacy**: Set to `false` if storing data yourself

#### **IsGSTN** (Mandatory)
- **Type**: Boolean
- **Default**: `false`
- **Description**: Sign GSTR1 data (India GST)
- **Mutual Exclusion**: Cannot be `true` if `IsGSTN3B` is `true`
- **File Format**: Base64 of GSTR1 JSON data

#### **IsGSTN3B** (Mandatory)
- **Type**: Boolean
- **Default**: `false`
- **Description**: Sign GSTR3B data (India GST)
- **Mutual Exclusion**: Cannot be `true` if `IsGSTN` is `true`
- **File Format**: Base64 of (Part A~Part B)

---

### 🔍 Advanced Placement

#### **IsCustomized** (Optional)
- **Type**: Boolean
- **Default**: `false`
- **Description**: Enable drag-and-drop signature placement
- **UI**: User can position signature anywhere on preview

#### **Searchtext** (Optional)
- **Type**: String
- **Description**: Text to search in PDF for signature placement
- **Example**: `"Sign Here"` - signature placed near this text
- **Requires**: `Anchor` parameter

#### **Anchor** (Conditional)
- **Type**: String
- **Required when**: `Searchtext` is provided
- **Options**: `"Top"`, `"Middle"`, `"Bottom"`
- **Description**: Position relative to found text

```
Example: Searchtext = "Signature:", Anchor = "Middle"

Document: "Please sign below
           Signature: ___________"
                    ↑
            Signature placed here (middle of "Signature:")
```

#### **ValidateAllPlaceholders** (Optional)
- **Type**: Boolean
- **Default**: `false`
- **Description**: Require all signature placeholders to be signed
- **When `false`**: Single click appends signature
- **When `true`**: User must select all placeholder locations

---

### 📝 Initials Support

#### **EnableInitials** (Optional)
- **Type**: Boolean
- **Default**: `false`
- **Description**: Display initials option in preview page
- **Use case**: For both signature and initials on same document

#### **IsInitialsCustomized** (Optional)
- **Type**: Boolean
- **Description**: Enable custom coordinates for initials
- **Requires**: `EnableInitials = true`

#### **SelectInitialsPage** (Conditional)
- **Type**: String
- **Description**: Page selection for initials (same options as `SelectPage`)
- **Requires**: `EnableInitials = true`

#### **InitialsPosition** (Conditional)
- **Type**: String
- **Description**: Position for initials (same options as `SignaturePosition`)
- **Requires**: `EnableInitials = true`

#### **InitialsCustomizeCoordinates** (Conditional)
- **Type**: String
- **Format**: Same as `CustomizeCoordinates`
- **Requires**: `IsInitialsCustomized = true`

#### **InitialsPagelevelCordinates** (Conditional)
- **Type**: String
- **Format**: Same as `PagelevelCoordinates`

#### **InitialsPageNumbers** (Conditional)
- **Type**: String
- **Format**: Comma-separated page numbers

---

### 🇮🇳 India-Specific (Aadhaar v2)

#### **EnableFetchSignerInfo** (Optional)
- **Type**: Boolean
- **Default**: `false`
- **Description**: Fetch user details from Aadhaar
- **Applicable**: Only for eSign v2 (Aadhaar-based)
- **Returns**: User information in response

#### **DynamicContent** (Optional)
- **Type**: String (Base64 encoded)
- **Description**: Add dynamic content to PDF signature appearance
- **Format**: Base64 of JSON array
- **Example Structure**:
```json
[
  {"Key": "Signed by", "Value": "John Doe"},
  {"Key": "Doc Id", "Value": "80ED2A8F36"},
  {"Key": "Date", "Value": "05 November 2025 16:15:42 IST"}
]
```
- **Keyword**: `"DateTime"` auto-populates current date/time

---

## Request Examples

### Example 1: Simple PDF Signature

```json
{
  "Name": "John Doe",
  "FileType": "PDF",
  "SignatureMode": "3",
  "AuthenticationMode": 1,
  "SelectPage": "LAST",
  "SignaturePosition": "Bottom-Right",
  "AuthToken": "your-auth-token",
  "File": "JVBERi0xLjQK...",
  "PreviewRequired": true,
  "SUrl": "/Success",
  "FUrl": "/Error",
  "CUrl": "/Cancel",
  "ReferenceNumber": "REF20240109001",
  "Enableuploadsignature": true,
  "Enablefontsignature": true,
  "EnableDrawSignature": true,
  "EnableeSignaturePad": false,
  "IsCompressed": false,
  "IsCosign": false,
  "Storetodb": false,
  "PageNumber": ""
}
```

### Example 2: Multi-Page Signature with Specific Coordinates

```json
{
  "Name": "Jane Smith",
  "FileType": "PDF",
  "SignatureMode": "1,2",
  "AuthenticationMode": 1,
  "SelectPage": "PAGE LEVEL",
  "SignaturePosition": "",
  "PagelevelCoordinates": "1,10,10,100,50;3,10,200,100,50",
  "AuthToken": "your-auth-token",
  "File": "JVBERi0xLjQK...",
  "PreviewRequired": false,
  "SUrl": "/Success",
  "FUrl": "/Error",
  "CUrl": "/Cancel",
  "ReferenceNumber": "REF20240109002",
  "IsCosign": true,
  "Storetodb": true,
  "PageNumber": ""
}
```

### Example 3: Co-signing Workflow

```json
{
  "Name": "Signer 1",
  "FileType": "PDF",
  "SignatureMode": "2",
  "SelectPage": "FIRST",
  "SignaturePosition": "Bottom-Left",
  "AuthToken": "your-auth-token",
  "File": "JVBERi0xLjQK...",
  "ReferenceNumber": "REF20240109003",
  "IsCosign": true,
  "Comment": "First signer - allows further signing"
}

// After first signature, use signed document for second signer:
{
  "Name": "Signer 2",
  "FileType": "PDF",
  "File": "<previously_signed_document>",
  "SignaturePosition": "Bottom-Right",
  "IsCosign": false,
  "Comment": "Last signer - locks document"
}
```

---

## Validation Rules

### Mandatory Field Combinations

```mermaid
graph TD
    A[FileType] --> B{Value?}
    B -->|PDF| C[All SignatureModes OK]
    B -->|XML/DATA| D[SignatureMode not 3]

    E[SelectPage] --> F{Value?}
    F -->|SPECIFY| G[PageNumber required]
    F -->|PAGE LEVEL| H[PagelevelCoordinates required]

    I[SignaturePosition] --> J{Value?}
    J -->|Customize| K[CustomizeCoordinates required]

    L[SignatureMode contains 3] --> M[At least one signature input enabled]
```

### Business Rules

1. **Reference Number Uniqueness**
   ```
   ❌ Reusing: REF001 → Error 108
   ✅ Unique: REF20240109153045123
   ```

2. **File Type vs Signature Mode**
   ```
   PDF:      Can use modes: 1,2,3,8,12,14
   XML/DATA: Can use modes: 1,2,8,12,14 (NOT 3)
   HASH:     Can use modes: 12
   ```

3. **Co-signing Flow**
   ```
   Signer 1: IsCosign = true  ✅ Allow next signer
   Signer 2: IsCosign = true  ✅ Allow next signer
   Signer 3: IsCosign = false ✅ Final signature
   ```

4. **eSignature Requirements**
   ```
   If SignatureMode contains "3":
   - Enableuploadsignature OR
   - Enablefontsignature OR
   - EnableDrawSignature OR
   - EnableeSignaturePad

   At least ONE must be true!
   ```

---

## Best Practices

### 1. Security

```javascript
// ✅ Good: Configuration-based
const request = {
  AuthToken: process.env.EMUDHRA_AUTH_TOKEN,
  SUrl: config.callbackBaseUrl + "/success",
  ReferenceNumber: generateUniqueRef()
};

// ❌ Bad: Hardcoded
const request = {
  AuthToken: "abc123...",
  SUrl: "https://localhost:7191/success"
};
```

### 2. Reference Number Generation

```csharp
// ✅ Excellent: Timestamp + Random
string refNumber = DateTime.Now.ToString("yyyyMMddHHmmssffffff");

// ✅ Good: UUID
string refNumber = Guid.NewGuid().ToString().Replace("-", "").Substring(0, 20);

// ❌ Bad: Sequential numbers (predictable)
int counter = 1;
string refNumber = "REF" + counter++;
```

### 3. File Encoding

```python
# ✅ Good: Proper Base64 encoding
with open('document.pdf', 'rb') as file:
    file_bytes = file.read()
    base64_string = base64.b64encode(file_bytes).decode('utf-8')

# ✅ Better: With compression for large files
if file_size > 1_000_000:  # > 1MB
    compressed = compress_7zip(file_bytes)
    base64_string = base64.b64encode(compressed).decode('utf-8')
    request['IsCompressed'] = True
```

### 4. Callback URLs

```javascript
// ✅ Good: Environment-aware
const baseUrl = process.env.NODE_ENV === 'production'
  ? 'https://myapp.com'
  : 'https://localhost:7191';

request.SUrl = `${baseUrl}/emSigner/success`;
request.FUrl = `${baseUrl}/emSigner/error`;
request.CUrl = `${baseUrl}/emSigner/cancel`;
```

### 5. Error Handling

```csharp
// Validate before sending
void ValidateRequest(SignRequest request)
{
    if (string.IsNullOrEmpty(request.Name))
        throw new ArgumentException("Name is required");

    if (string.IsNullOrEmpty(request.AuthToken))
        throw new ArgumentException("AuthToken is required");

    if (request.SignatureMode.Contains("3") &&
        !request.Enableuploadsignature &&
        !request.Enablefontsignature &&
        !request.EnableDrawSignature)
    {
        throw new ArgumentException(
            "For eSignature, at least one signature input method must be enabled"
        );
    }

    // More validations...
}
```

---

## Common Mistakes

### ❌ Don't Do This

```json
{
  "ReferenceNumber": "REF001",  // ❌ Not unique
  "AuthToken": "",              // ❌ Empty token
  "File": "not-base64",         // ❌ Not Base64 encoded
  "SignatureMode": "3",         // ❌ For XML (should not use mode 3)
  "FileType": "XML",
  "Enableuploadsignature": false,  // ❌ No signature input enabled
  "Enablefontsignature": false,
  "EnableDrawSignature": false
}
```

### ✅ Do This Instead

```json
{
  "ReferenceNumber": "REF20240109153045",
  "AuthToken": "valid-uuid-token",
  "File": "JVBERi0xLjQKJeLjz9MK...",
  "SignatureMode": "1,2",
  "FileType": "XML",
  "Enableuploadsignature": true,
  "Enablefontsignature": true,
  "EnableDrawSignature": true
}
```

---

## Related Documentation

- [Integration Guide](./INTEGRATION_GUIDE.md) - Complete integration steps
- [API Reference](./API_REFERENCE.md) - API endpoints
- [Error Handling](./ERROR_HANDLING.md) - Error codes and solutions

---

**Questions?** Open an issue or check the [FAQ](./FAQ.md)
