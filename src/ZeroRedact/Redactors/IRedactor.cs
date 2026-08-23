using System.Net.Mail;

namespace ZeroRedact
{
    /// <summary>
    /// Implements redaction capabilities.
    /// </summary>
    public interface IRedactor
    {
        /// <summary>
        /// Redacts the provided string.
        /// </summary>
        /// <param name="value">The string to redact.</param>
        string RedactString(ReadOnlySpan<char> value);

        /// <summary>
        /// Redacts the provided string.
        /// </summary>
        /// <param name="value">The string to redact.</param>
        /// <param name="redactorOptions">The redactorOptions to control redaction behavior.</param>
        string RedactString(ReadOnlySpan<char> value, StringRedactorOptions redactorOptions);

        /// <summary>
        /// Redacts the provided email address.
        /// </summary>
        /// <param name="emailAddress">The email address to redact.</param>
        string RedactEmailAddress(ReadOnlySpan<char> emailAddress);

        /// <summary>
        /// Redacts the provided email address.
        /// </summary>
        /// <param name="emailAddress">The email address to redact.</param>
        /// <param name="redactorOptions">The options to control redaction behavior.</param>
        string RedactEmailAddress(ReadOnlySpan<char> emailAddress, EmailAddressRedactorOptions redactorOptions);

        /// <summary>
        /// Redacts the provided email address.
        /// </summary>
        /// <param name="emailAddress">The email address to redact.</param>
        string RedactEmailAddress(MailAddress emailAddress);

        /// <summary>
        /// Redacts the provided email address.
        /// </summary>
        /// <param name="emailAddress">The email address to redact.</param>
        /// <param name="redactorOptions">The options to control redaction behavior.</param>
        string RedactEmailAddress(MailAddress emailAddress, EmailAddressRedactorOptions redactorOptions);

        /// <summary>
        /// Redacts the provided date.
        /// </summary>
        /// <param name="date">The date to redact.</param>
        /// <returns>Returns redacted short date formatted for the current <see cref="System.Globalization.CultureInfo"/>.</returns>
        string RedactDate(DateTime date);

        /// <summary>
        /// Redacts the provided date.
        /// </summary>
        /// <param name="date">The date to redact.</param>
        /// <param name="redactorOptions">The options to control redaction behavior.</param>
        /// <returns>Returns redacted short date formatted for the current <see cref="System.Globalization.CultureInfo"/>.</returns>
        string RedactDate(DateTime date, DateRedactorOptions redactorOptions);

        /// <summary>
        /// Redacts the provided date.
        /// </summary>
        /// <param name="date">The date to redact.</param>
        /// <returns>Returns redacted short date formatted for the current <see cref="System.Globalization.CultureInfo"/>.</returns>
        string RedactDate(DateOnly date);

        /// <summary>
        /// Redacts the provided date.
        /// </summary>
        /// <param name="date">The date to redact.</param>
        /// <param name="redactorOptions">The options to control redaction behavior.</param>
        /// <returns>Returns redacted short date formatted for the current <see cref="System.Globalization.CultureInfo"/>.</returns>
        string RedactDate(DateOnly date, DateRedactorOptions redactorOptions);

        /// <summary>
        /// Redacts the provided credit card number.
        /// </summary>
        /// <param name="creditCardNumber">The credit card number to redact.</param>
        string RedactCreditCard(ReadOnlySpan<char> creditCardNumber);

        /// <summary>
        /// Redacts the provided credit card number.
        /// </summary>
        /// <param name="creditCardNumber">The credit card number to redact.</param>
        /// <param name="redactorOptions">The options to control redaction behavior.</param>
        string RedactCreditCard(ReadOnlySpan<char> creditCardNumber, CreditCardRedactorOptions redactorOptions);

        /// <summary>
        /// Redacts the provided phone number.
        /// </summary>
        /// <param name="phoneNumber">The phone number to redact.</param>
        string RedactPhoneNumber(ReadOnlySpan<char> phoneNumber);

        /// <summary>
        /// Redacts the provided phone number.
        /// </summary>
        /// <param name="phoneNumber">The phone number to redact.</param>
        /// <param name="redactorOptions">The options to control redaction behavior.</param>
        string RedactPhoneNumber(ReadOnlySpan<char> phoneNumber, PhoneNumberRedactorOptions redactorOptions);

        /// <summary>
        /// Redacts the provided IPv4 address.
        /// </summary>
        /// <param name="ipAddress">The IPv4 address to redact.</param>
        string RedactIPv4Address(ReadOnlySpan<char> ipAddress);

        /// <summary>
        /// Redacts the provided IPv4 address.
        /// </summary>
        /// <param name="ipAddress">The IPv4 address to redact.</param>
        /// <param name="redactorOptions">The options to control redaction behavior.</param>
        string RedactIPv4Address(ReadOnlySpan<char> ipAddress, IPv4AddressRedactorOptions redactorOptions);

        /// <summary>
        /// Redacts the provided IPv6 address.
        /// </summary>
        /// <param name="ipAddress">The IPv6 address to redact</param>
        string RedactIPv6Address(ReadOnlySpan<char> ipAddress);

        /// <summary>
        /// Redacts the provided IPv6 address.
        /// </summary>
        /// <param name="ipAddress">The IPv6 address to redact.</param>
        /// <param name="redactorOptions">The options to control redaction behavior.</param>
        string RedactIPv6Address(ReadOnlySpan<char> ipAddress, IPv6AddressRedactorOptions redactorOptions);

        /// <summary>
        /// Redacts the provided MAC address.
        /// </summary>
        /// <param name="macAddress">The MAC address to redact.</param>
        string RedactMACAddress(ReadOnlySpan<char> macAddress);

        /// <summary>
        /// Redacts the provided MAC address.
        /// </summary>
        /// <param name="macAddress">The MAC address to redact.</param>
        /// <param name="redactorOptions">The options to control redaction behavior.</param>
        string RedactMACAddress(ReadOnlySpan<char> macAddress, MACAddressRedactorOptions redactorOptions);
    }
}
