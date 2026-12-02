namespace ZeroRedact.Validators
{
    internal static class IPv6Validator
    {
        private const int MaxDigitsPerGroup = 4;

        // Accepts "2001:db8::1", a zone "fe80::1%eth0", an embedded IPv4 address "::ffff:192.168.1.1" and,
        // as written by IPEndPoint, "[2001:db8::1]:8080".
        public static bool IsValidForRedaction(ReadOnlySpan<char> ipAddress)
        {
            if (!ipAddress.IsEmpty && ipAddress[0] == '[')
            {
                var closingBracket = ipAddress.IndexOf(']');
                if (closingBracket == -1)
                {
                    return false;
                }

                var port = ipAddress[(closingBracket + 1)..];
                if (!port.IsEmpty && !(port[0] == ':' && IPv4Validator.IsPort(port[1..])))
                {
                    return false;
                }

                ipAddress = ipAddress[1..closingBracket];
            }

            var zoneSeparator = ipAddress.IndexOf('%');
            if (zoneSeparator != -1)
            {
                if (!IsZone(ipAddress[(zoneSeparator + 1)..]))
                {
                    return false;
                }

                ipAddress = ipAddress[..zoneSeparator];
            }

            // An embedded IPv4 address takes the place of the last two groups.
            var expectedColonCount = 7;
            if (ipAddress.Contains('.'))
            {
                var lastColon = ipAddress.LastIndexOf(':');
                if (!IPv4Validator.HasFourOctets(ipAddress[(lastColon + 1)..]))
                {
                    return false;
                }

                ipAddress = ipAddress[..(lastColon + 1)];
                expectedColonCount = 6;
            }

            return HasOnlyGroups(ipAddress)
                && (ipAddress.IndexOf("::") != -1 || ipAddress.Count(':') == expectedColonCount);
        }

        private static bool HasOnlyGroups(ReadOnlySpan<char> ipAddress)
        {
            var digitCount = 0;

            foreach (var c in ipAddress)
            {
                if (char.IsAsciiHexDigit(c))
                {
                    digitCount++;

                    // ShowLastQuartet copies the last group as is, so its length must be limited.
                    if (digitCount > MaxDigitsPerGroup)
                    {
                        return false;
                    }
                }
                else if (c == ':')
                {
                    digitCount = 0;
                }
                else
                {
                    return false;
                }
            }

            return true;
        }

        private static bool IsZone(ReadOnlySpan<char> zone)
        {
            foreach (var c in zone)
            {
                if (!char.IsAsciiLetterOrDigit(c) && c is not ('.' or '-' or '_'))
                {
                    return false;
                }
            }

            return !zone.IsEmpty;
        }
    }
}
