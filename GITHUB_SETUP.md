# GitHub Repository Setup Guide

This guide helps you prepare your eMudhra Signer Gateway integration project for GitHub as a public repository.

## 📁 Recommended Repository Structure

```
emsigner-gateway-integration/
│
├── README.md                          # Main project overview
├── LICENSE                            # MIT License
├── CONTRIBUTING.md                    # Contribution guidelines
├── .gitignore                         # Git ignore rules
├── GITHUB_SETUP.md                    # This file
│
├── docs/                              # Documentation
│   ├── INTEGRATION_GUIDE.md          # Detailed integration steps
│   ├── API_REFERENCE.md              # API documentation
│   ├── ERROR_HANDLING.md             # Error codes & troubleshooting
│   ├── SECURITY.md                   # Security best practices
│   ├── FAQ.md                        # Frequently asked questions
│   └── images/                       # Documentation images
│       └── flows/                    # Flow diagrams
│
├── dotnet/                           # .NET Core implementation
│   ├── README.md                     # .NET specific setup
│   ├── src/                          # Source code
│   │   ├── Controllers/
│   │   ├── Models/
│   │   └── Services/
│   ├── examples/                     # .NET examples
│   ├── tests/                        # .NET tests
│   └── docs/                         # .NET specific docs
│
├── java/                             # Java implementation (future)
│   ├── README.md
│   ├── src/
│   ├── examples/
│   └── tests/
│
├── python/                           # Python implementation (future)
│   ├── README.md
│   ├── emsigner/                     # Package directory
│   ├── examples/
│   └── tests/
│
├── nodejs/                           # Node.js implementation (future)
│   ├── README.md
│   ├── src/
│   ├── examples/
│   └── tests/
│
├── php/                              # PHP implementation (future)
│   ├── README.md
│   ├── src/
│   └── examples/
│
└── examples/                         # Common examples
    ├── sample-documents/             # Sample PDFs, XMLs
    ├── test-certificate.cer          # Test certificate (NOT production!)
    └── request-templates/            # JSON request templates
```

## 🚀 Step-by-Step Setup

### Step 1: Reorganize Current Code

Move your .NET implementation into a subdirectory:

```bash
# Create new structure
mkdir dotnet
mkdir dotnet/src
mkdir dotnet/examples
mkdir dotnet/tests

# Move existing files
mv controller dotnet/src/Controllers
mv model dotnet/src/Models
mv Views dotnet/src/Views
mv wwwroot dotnet/src/wwwroot
mv *.cs dotnet/src/
mv *.csproj dotnet/
mv *.sln dotnet/

# Create dotnet README
# (Template provided below)
```

### Step 2: Clean Sensitive Data

**CRITICAL**: Remove all sensitive information before pushing to GitHub!

```bash
# Check for sensitive data
grep -r "AuthToken" . --exclude-dir={bin,obj,node_modules}
grep -r "password" . --exclude-dir={bin,obj,node_modules}
grep -r "certificate" . --exclude-dir={bin,obj,node_modules}

# Remove sensitive files
rm -f Resource/certificate.cer  # Remove real certificate
rm -f appsettings.Production.json  # Remove production config

# Replace with examples
cp certificate.cer examples/test-certificate.cer  # If safe for testing
```

**Create safe configuration template**:

```json
// appsettings.example.json
{
  "eMudhra": {
    "AuthToken": "YOUR_AUTH_TOKEN_HERE",
    "CertificatePath": "./examples/test-certificate.cer",
    "GatewayUrl": "https://demogateway-core.emsigner.com/Secure/index",
    "SuccessUrl": "/emSigner/emSignerResponse",
    "FailureUrl": "/Error",
    "CancelUrl": "/Cancel"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  }
}
```

### Step 3: Update Configuration

1. **Hardcoded paths**: Replace absolute paths with relative paths

   ```csharp
   // ❌ Before (in emsignerController.cs line 21, 25)
   string jsonRequest = System.IO.File.ReadAllText(
       @"D:\OneDrive - eMudhra Limited\development\...\Request\Adhar.json"
   );
   string certificate =
       @"D:\OneDrive - eMudhra Limited\development\...\certificate.cer";

   // ✅ After
   string jsonRequest = System.IO.File.ReadAllText(
       Path.Combine(_hostEnvironment.ContentRootPath, "Request", "Adhar.json")
   );
   string certificate = _configuration["eMudhra:CertificatePath"];
   ```

2. **Use configuration injection**:

   ```csharp
   public class emsignerController : Controller
   {
       private readonly IConfiguration _configuration;
       private readonly IWebHostEnvironment _hostEnvironment;

       public emsignerController(
           IConfiguration configuration,
           IWebHostEnvironment hostEnvironment)
       {
           _configuration = configuration;
           _hostEnvironment = hostEnvironment;
       }
   }
   ```

### Step 4: Create .NET README

Create `dotnet/README.md`:

```markdown
# eMudhra Signer Gateway - .NET Core 8.0 Implementation

Complete implementation of eMudhra Signer Gateway integration in .NET Core 8.0.

## Prerequisites

- .NET 8.0 SDK or later
- Visual Studio 2022 or VS Code
- eMudhra account with AuthToken

## Installation

```bash
# Clone repository
git clone https://github.com/yourusername/emsigner-gateway-integration.git
cd emsigner-gateway-integration/dotnet

# Restore packages
dotnet restore

# Build project
dotnet build
```

## Configuration

1. Copy configuration template:
   ```bash
   cp appsettings.example.json appsettings.json
   ```

2. Update `appsettings.json` with your credentials:
   ```json
   {
     "eMudhra": {
       "AuthToken": "your-actual-token",
       "CertificatePath": "./certificate.cer"
     }
   }
   ```

3. Place your eMudhra certificate in the project root

## Running

```bash
dotnet run
```

Navigate to: `https://localhost:7191`

## Project Structure

```
dotnet/
├── src/
│   ├── Controllers/         # MVC Controllers
│   ├── Models/              # Data models & encryption
│   └── Views/               # Razor views
├── examples/                # Usage examples
└── tests/                   # Unit tests
```

## Dependencies

- Newtonsoft.Json 13.0.3
- Portable.BouncyCastle 1.9.0

## Examples

See [examples/](./examples/) for usage examples.

## Documentation

- [Integration Guide](../docs/INTEGRATION_GUIDE.md)
- [API Reference](../docs/API_REFERENCE.md)
- [Error Handling](../docs/ERROR_HANDLING.md)
```

### Step 5: Initialize Git Repository

```bash
# Navigate to project root
cd /path/to/emsignerGatewayNetcore

# Initialize Git (if not already)
git init

# Add all files
git add .

# Initial commit
git commit -m "Initial commit: .NET Core implementation with documentation"
```

### Step 6: Create GitHub Repository

1. **Go to GitHub**: https://github.com/new

2. **Repository settings**:
   - Repository name: `emsigner-gateway-integration`
   - Description: "Multi-language integration guide for eMudhra Signer Gateway - Digital signature solutions for PDF, XML, and Data signing"
   - Visibility: **Public** ✅
   - Initialize: **Don't** initialize with README (you already have one)

3. **Connect local to GitHub**:
   ```bash
   git remote add origin https://github.com/YOUR-USERNAME/emsigner-gateway-integration.git
   git branch -M main
   git push -u origin main
   ```

### Step 7: Configure Repository Settings

On GitHub, configure these settings:

#### General Settings
- ✅ Allow squash merging
- ✅ Allow auto-merge
- ✅ Automatically delete head branches

#### Features
- ✅ Wikis (for additional documentation)
- ✅ Issues (for bug tracking)
- ✅ Discussions (for Q&A)

#### Topics
Add relevant topics for discoverability:
```
digital-signature
emsigner
emudhra
pdf-signing
esign
dotnet-core
integration
encryption
rsa
aes
```

### Step 8: Add GitHub Actions (Optional)

Create `.github/workflows/dotnet.yml`:

```yaml
name: .NET Build and Test

on:
  push:
    branches: [ main, develop ]
  pull_request:
    branches: [ main ]

jobs:
  build:
    runs-on: ubuntu-latest

    steps:
    - uses: actions/checkout@v3

    - name: Setup .NET
      uses: actions/setup-dotnet@v3
      with:
        dotnet-version: 8.0.x

    - name: Restore dependencies
      run: dotnet restore dotnet/emsignerGatewayNetcore.csproj

    - name: Build
      run: dotnet build dotnet/emsignerGatewayNetcore.csproj --no-restore

    - name: Test
      run: dotnet test dotnet/ --no-build --verbosity normal
```

### Step 9: Create Issue Templates

Create `.github/ISSUE_TEMPLATE/bug_report.md`:

```markdown
---
name: Bug Report
about: Report a bug or issue
title: '[BUG] '
labels: bug
assignees: ''
---

## Bug Description
A clear description of the bug.

## Environment
- Language/Framework: [e.g., .NET Core 8.0]
- OS: [e.g., Windows 11, Ubuntu 22.04]
- Version: [e.g., 1.0.0]

## Steps to Reproduce
1. Step 1
2. Step 2
3. Step 3

## Expected Behavior
What should happen

## Actual Behavior
What actually happens

## Error Messages
```
Paste error messages here (remove sensitive data!)
```

## Additional Context
Any other relevant information
```

Create `.github/ISSUE_TEMPLATE/feature_request.md`:

```markdown
---
name: Feature Request
about: Suggest a new feature or enhancement
title: '[FEATURE] '
labels: enhancement
assignees: ''
---

## Feature Description
Clear description of the feature

## Use Case
Why is this feature needed?

## Proposed Solution
How should this work?

## Alternatives Considered
Other approaches you've thought about

## Additional Context
Any other relevant information
```

### Step 10: Create Wiki Pages (On GitHub)

After pushing to GitHub, create wiki pages:

1. **Home** - Welcome and navigation
2. **Getting Started** - Quick start guide
3. **Troubleshooting** - Common issues
4. **Language Examples** - Code snippets
5. **FAQ** - Frequently asked questions

## 📝 Pre-Publish Checklist

Before making repository public:

### Security Review
- [ ] No hardcoded AuthTokens
- [ ] No production certificates committed
- [ ] No sensitive paths or credentials
- [ ] .gitignore properly configured
- [ ] appsettings.Production.json excluded

### Code Quality
- [ ] All absolute paths converted to relative
- [ ] Configuration properly externalized
- [ ] Code commented and documented
- [ ] Examples work correctly
- [ ] No broken links in documentation

### Documentation
- [ ] README.md complete and accurate
- [ ] CONTRIBUTING.md present
- [ ] LICENSE file included
- [ ] Integration guide complete
- [ ] Error handling documented

### Repository
- [ ] .gitignore configured
- [ ] GitHub Actions (optional) configured
- [ ] Issue templates created
- [ ] Repository topics added
- [ ] Description and website URL set

## 🎯 Post-Publish Steps

After making repository public:

1. **Announce** on social media/forums
2. **Submit** to awesome lists (awesome-dotnet, etc.)
3. **Share** on developer communities
4. **Monitor** issues and PRs
5. **Update** regularly with new features

## 📊 Promoting Your Repository

### Add Badges to README

```markdown
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![.NET](https://img.shields.io/badge/.NET-8.0-blue.svg)](https://dotnet.microsoft.com)
[![GitHub Stars](https://img.shields.io/github/stars/yourusername/emsigner-gateway-integration.svg)](https://github.com/yourusername/emsigner-gateway-integration/stargazers)
[![GitHub Issues](https://img.shields.io/github/issues/yourusername/emsigner-gateway-integration.svg)](https://github.com/yourusername/emsigner-gateway-integration/issues)
[![PRs Welcome](https://img.shields.io/badge/PRs-welcome-brightgreen.svg)](CONTRIBUTING.md)
```

### Share On

- Reddit (r/dotnet, r/programming, r/csharp)
- Dev.to
- Hashnode
- LinkedIn
- Twitter/X
- eMudhra community forums

## 🔒 Security

### Security Policy

Create `SECURITY.md`:

```markdown
# Security Policy

## Reporting a Vulnerability

If you discover a security vulnerability, please email:
security@yourdomain.com

Do NOT open a public issue for security vulnerabilities.

## Supported Versions

| Version | Supported          |
| ------- | ------------------ |
| 1.x.x   | :white_check_mark: |

## Security Best Practices

When using this integration:
- Never commit AuthTokens or certificates
- Use environment variables for credentials
- Keep dependencies updated
- Use HTTPS exclusively
- Validate all input parameters
```

## 📞 Support

Need help setting up? Check:

- [GitHub Discussions](https://github.com/yourusername/emsigner-gateway-integration/discussions)
- [Issues](https://github.com/yourusername/emsigner-gateway-integration/issues)
- [Documentation](./docs/)

---

**Ready to go public!** 🚀

Once you've completed this checklist, your repository will be ready for the open-source community!
