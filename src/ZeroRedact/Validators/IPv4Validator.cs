namespace ZeroRedact.Validators
{
    internal static class IPv4Validator
    {
        private const int MaxDigitsPerOctet = 3;
        private const int MaxDigitsPerPort = 5;

        // Accepts "192.168.1.1" and, as written by IPEndPoint, "192.168.1.1:8080".
        public static bool IsValidForRedaction(ReadOnlySpan<char> ipAddress)
        {
            var portSeparator = ipAddress.IndexOf(':');
            if (portSeparator == -1)
            {
                return HasFourOctets(ipAddress);
            }

            return HasFourOctets(ipAddress[..portSeparator]) && IsPort(ipAddress[(portSeparator + 1)..]);
        }

        internal static bool HasFourOctets(ReadOnlySpan<char> ipAddress)
        {
            var dotCount = 0;
            var digitCount = 0;

            foreach (var c in ipAddress)
            {
                if (char.IsAsciiDigit(c))
                {
                    digitCount++;

                    // ShowLastOctet copies the last octet as is, so its length must be limited.
                    if (digitCount > MaxDigitsPerOctet)
                    {
                        return false;
                    }
                }
                else if (c == '.' && digitCount > 0)
                {
                    dotCount++;
                    digitCount = 0;
                }
                else
                {
                    return false;
                }
            }

            return dotCount == 3 && digitCount > 0;
        }

        internal static bool IsPort(ReadOnlySpan<char> port)
        {
            return port.Length is > 0 and <= MaxDigitsPerPort && !port.ContainsAnyExceptInRange('0', '9');
        }
    }
}
