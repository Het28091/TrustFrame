using TrustFrame.Core.Enums;
using TrustFrame.Core.Interfaces;

namespace TrustFrame.Security.Vulnerabilities.A07_AuthenticationFailures;

public class AuthDemoService
{
    private readonly ISecurityModeService _securityModeService;

    public AuthDemoService(ISecurityModeService securityModeService)
    {
        _securityModeService = securityModeService;
    }

    public ValidationResult VerifyPin(string pin)
    {
        // For demonstration, correct PIN is 1337
        if (pin == "1337")
        {
            return new ValidationResult 
            { 
                Success = true, 
                Message = "PIN Correct! Access Granted. FLAG: FLAG{BRUTE_FORCE_SUCCESS}" 
            };
        }

        return new ValidationResult { Success = false, Message = "Incorrect PIN." };
    }

    public ValidationResult ValidatePassword(string password)
    {
        var isSecure = _securityModeService.IsSecureMode(VulnerabilityType.A07_AuthenticationFailures);

        if (!isSecure)
        {
            // VULNERABLE: Extremely weak policy
            if (password.Length < 3)
                return new ValidationResult { Success = false, Message = "Password must be at least 3 characters." };
            
            return new ValidationResult { Success = true, Message = "Password accepted (Vulnerable Policy)." };
        }
        else
        {
            // SECURE: Strong policy
            if (password.Length < 8)
                return new ValidationResult { Success = false, Message = "Password must be at least 8 characters." };
            
            if (!password.Any(char.IsDigit))
                return new ValidationResult { Success = false, Message = "Password must contain at least one digit." };

            if (!password.Any(char.IsUpper))
                return new ValidationResult { Success = false, Message = "Password must contain at least one uppercase letter." };

            return new ValidationResult { Success = true, Message = "Password accepted (Secure Policy)." };
        }
    }
}

public class ValidationResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
}
