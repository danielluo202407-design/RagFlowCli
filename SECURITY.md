# Security Policy

## Supported Versions

| Version | Supported          |
| ------- | ------------------ |
| 2.4.x   | :white_check_mark: |
| 2.3.x   | :white_check_mark: |
| < 2.3   | :x:                |

## Reporting a Vulnerability

We take the security of RAGFlowCli seriously. If you have discovered a security vulnerability, we appreciate your help in disclosing it to us in a responsible manner.

### How to Report

**Please do NOT report security vulnerabilities through public GitHub issues.**

Instead, please report them via email to: your.email@example.com

You should receive a response within 48 hours. If for some reason you do not, please follow up via email to ensure we received your original message.

### What to Include

Please include the following information in your report:

- Type of issue (e.g. buffer overflow, SQL injection, cross-site scripting, etc.)
- Full paths of source file(s) related to the manifestation of the issue
- The location of the affected source code (tag/branch/commit or direct URL)
- Any special configuration required to reproduce the issue
- Step-by-step instructions to reproduce the issue
- Proof-of-concept or exploit code (if possible)
- Impact of the issue, including how an attacker might exploit it

### What to Expect

- **Acknowledgment**: We will acknowledge receipt of your vulnerability report within 48 hours.
- **Assessment**: We will assess the vulnerability and determine its severity.
- **Fix**: We will work on a fix and coordinate the release with you.
- **Credit**: We will credit you in our security advisory (unless you prefer to remain anonymous).

## Security Best Practices

When using RAGFlowCli, please follow these security best practices:

### API Key Protection

- **Never commit API keys** to version control
- Use environment variables or configuration files that are excluded from git
- Rotate API keys periodically
- Use API keys with minimal required permissions

```bash
# Set via environment variable
export RAGFLOW_API_KEY="your-api-key-here"

# Or use a config file (already in .gitignore)
# config.json is excluded from version control
```

### Configuration Security

- The default `config.json` location is excluded from git
- Never share configuration files containing credentials
- Use `config show` to verify what's stored (API key is masked)

### Network Security

- All API communication uses HTTPS
- Verify the `BASE_URL` points to a trusted RAGFlow instance
- Be cautious when using custom or self-hosted RAGFlow servers

## Security Features

RAGFlowCli includes the following security features:

- **Input Validation**: All user inputs are validated before processing
- **Error Handling**: Sensitive information is not exposed in error messages
- **Secure HTTP**: All API calls use HTTPS with certificate validation
- **Credential Masking**: API keys are masked in logs and output

## Security Updates

Security updates will be released as patch versions and announced via:

- GitHub Security Advisories
- CHANGELOG.md
- Release notes

We recommend always using the latest supported version.

---

Thank you for helping keep RAGFlowCli and our users safe!