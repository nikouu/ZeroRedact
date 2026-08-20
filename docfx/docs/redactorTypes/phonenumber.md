# Phone Number

The following show examples of all the phone number redactor types:

```csharp
var redactor = new Redactor();
var phoneNumber = "212-456-7890";

// Uses default redactor (Full)
// returns "***-***-****"
var fullRedaction = redactor.RedactPhoneNumber(phoneNumber);

// returns "************"
var allOptions = new PhoneNumberRedactorOptions { RedactorType = PhoneNumberRedaction.All };
var allRedaction = redactor.RedactPhoneNumber(phoneNumber, allOptions);

// returns "********"
var fixedLengthOptions = new PhoneNumberRedactorOptions { RedactorType = PhoneNumberRedaction.FixedLength };
var fixedLengthRedaction = redactor.RedactPhoneNumber(phoneNumber, fixedLengthOptions);

// returns "***-***-7890"
var showLastFourOptions = new PhoneNumberRedactorOptions { RedactorType = PhoneNumberRedaction.ShowLastFour };
var showLastFourRedaction = redactor.RedactPhoneNumber(phoneNumber, showLastFourOptions);
```

## ShowLastFour and short inputs

`ShowLastFour` reveals the last four digits only when there are more than four digits to hide behind. The boundaries:

```csharp
// Exactly four digits: the "last four" is the whole number, so all four are shown.
// returns "1234"
redactor.RedactPhoneNumber("1234", showLastFourOptions);

// Fewer than four digits: a "last four" cannot exist, so the input is treated as
// invalid and every digit is redacted (non-digit characters are preserved).
// returns "***"
redactor.RedactPhoneNumber("911", showLastFourOptions);

// returns "* * *"
redactor.RedactPhoneNumber("1 2 3", showLastFourOptions);
```

This is deliberate: when a redaction type's contract cannot be satisfied, ZeroRedact fails towards secrecy rather than disclosure (see [general design — data safety](../design/general-design.md)).