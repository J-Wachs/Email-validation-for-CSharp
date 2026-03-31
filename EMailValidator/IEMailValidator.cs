namespace EMailValidator;

public interface IEMailValidator
{
    (bool IsValid, string? ErrorMessage) IsValidExternalEmail(string email);
}
