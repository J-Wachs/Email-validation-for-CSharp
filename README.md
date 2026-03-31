# EMail Address Validation

When you allow users to enter an email address on your website, or customers on your SaaS solution, it is important to
ensure that the email address is correct. One solution is to use the C# class `MailAddress`, which is a part of the standard
libraries for C#, as it will perform validation of the email address.

However, the problem is that the validation is not strong enough when what you want, is to be able to send emails from
your system to users/customers. One issue is, that `MailAddress` allow for the domain part of the email, to not have a TLD
as suffix, which is fine, if you have the host defined in e.g. your Hosts file.

You can read about `MailAddress` and it's build-in validation rules at Microsoft's website:
https://learn.microsoft.com/en-us/dotnet/api/system.net.mail.mailaddress?view=net-10.0

The method `IsValidExternalEmail` in the class `EmailValidator.cs` in this repo, validates the provided email address
for the following:

* The domain name **must not** be enclosed in `[` and `]`
* The domain name must have a TLD (Top Level Domain), it must have the format `domainname.{TLD}`, for example
  `user@mydomain.com`
* The email address must be **correctly formatted**, for example:
  * `user@mydomain.com`
  * `"John Doe" <john.doe@mydomain.com>`
* The domain name must **exist** (verified via a DNS lookup)

Besides the `EmailValidator` class the repo contains a console testprogram.
