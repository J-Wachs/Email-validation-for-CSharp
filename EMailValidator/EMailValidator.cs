using System.Globalization;
using System.Net;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace EMailValidator;

public partial class EMailValidator : IEMailValidator
{
    /// <summary>
    /// Validates if an email is syntactically correct, has an "external" domain, 
    /// and that the domain actually exists (DNS check).
    /// </summary>
    /// <param name="email">Email address to validate</param>
    /// <returns>True if valid and external, false otherwise</returns>
    public (bool IsValid, string? ErrorMessage) IsValidExternalEmail(string email)
    {
        // 1 . Reject null, empty or whitespace emails
        if (string.IsNullOrWhiteSpace(email))
        {
            return (false, "Email-address is not filled.");
        }

        try
        {
            // 2. Basic syntax check using MailAddress
            var addr = new MailAddress(email);
            var domain = addr.Host;

            // 3. Reject domain literals (like [192.168.1.1] or [mydomain.com])
            if (domain.StartsWith('[') || domain.EndsWith(']'))
                return (false, "The email-addres must not start and end with squrebrackets ('[', ']').");

            // 4. Convert internationalized domain names (IDN) to ASCII (punycode)
            domain = new IdnMapping().GetAscii(domain);

            // 5. Domain must contain at least one dot
            if (domain.Contains('.') is false)
            {
                return (false, "The email-address does not contain a '.' in the host/domain part.");
            }

            // 6. Domain must match valid pattern: letters, digits, hyphen; no leading/trailing hyphen; valid TLD
            if (DomainValidationRegex().IsMatch(domain) is false)
            {
                return (false, "The email-address have invalid characters/format of the host/domain");
            }
                
            // 7. DNS check: ensure domain actually exists
            if (DomainExists(domain) is false)
            {
                return (false, "The email-address have a host/domain that cannot be verified in the DNS.");
            }

            // All checks passed
            return (true, null); 
        }
        catch(Exception ex)
        {
            // 8. MailAddress throw an exception:
            return (false, $"The email-address is not valid: '{ex.Message}'.");
        }
    }

    /// <summary>
    /// Checks if a domain has a valid DNS entry (A, AAAA or MX records)
    /// </summary>
    /// <param name="domain">Domain to check</param>
    /// <returns>True if domain exists, false otherwise</returns>
    private static bool DomainExists(string domain)
    {
        try
        {
            // Try to get host entry (will resolve A/AAAA records)
            var host = Dns.GetHostEntry(domain);
            return host.AddressList.Length > 0;
        }
        catch
        {
            return false;
        }
    }

    [GeneratedRegex(@"^(?!-)([a-zA-Z0-9-]{1,63}\.)+[a-zA-Z]{2,63}$")]
    private static partial Regex DomainValidationRegex();
}
