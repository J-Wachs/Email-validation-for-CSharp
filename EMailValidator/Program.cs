using EMailValidator;

Console.WriteLine("Demo of the EMailValidator class/method");
Console.WriteLine("---------------------------------------");

IEMailValidator validatorClass = new EMailValidator.EMailValidator();

Console.WriteLine("Enter an email address to test. Press [ENTER] with no email address to terminate.");

Console.Write("Entry: ");
var email = Console.ReadLine();

while (string.IsNullOrEmpty(email) is false)
{
    var result = validatorClass.IsValidExternalEmail(email);
    if (result is (true, null))
    {
        Console.WriteLine("=> The email entered is valid.");
    }
    else
    {
        Console.WriteLine($"=> {result.ErrorMessage}");
    }

    Console.WriteLine("");
    Console.Write("Entry: ");
    email = Console.ReadLine();
}


