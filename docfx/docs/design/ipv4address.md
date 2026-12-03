# IPv4 Address

| Redacted output            | Used | Type                                    | Notes                                                                                                                                                            |
| -------------------------- | ---- | --------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 192.168.1.146              | -    | No redaction                            | Not the goal for this project. While there could be an option for it, that would be more "moving parts" to maintain and test                                     |
| \*\*\*\*\*\*\*\*\*\*\*\*\* | ✅   | Full redaction                          | Same length as the original string                                                                                                                               |
| \*\*\*\*\*\*\*\*           | ✅   | Fixed length full redaction             | Fixed size, probably doesn't give away the underlying data length, only that there is redacted data (unless the redaction length is the same as the data length) |
| \*\*\*.\*\*\*.\*.\*\*\*    | ✅   | Full digit redaction, partial redaction | Preserves separators, obvious it's an IPv4 address                                                                                                               |
| \*\*\*.\*\*\*.\*.146       | ✅   | Show last octet, partial redaction      | Useful due to log messages or user display without giving up too much                                                                                            |

The decision making to include a redaction type:
1. It should be clear an IPv4 address is being redacted.

## Notes
- Subnets aren't supported
- An address can have a port. `ShowLastOctet` shows the last octet and the port: `192.168.1.1:8080` gives `***.***.*.1:8080`.