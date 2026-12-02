namespace ZeroRedact.Validators
{
    internal class MACAddressValidator
    {
        private const int MaxDigitsPerByte = 2;

        // EUI-48 has 6 bytes and EUI-64 has 8, all split by the same separator.
        public static bool IsValidForRedaction(ReadOnlySpan<char> macAddress)
        {
            var separator = '\0';
            var separatorCount = 0;
            var digitCount = 0;

            foreach (var c in macAddress)
            {
                if (char.IsAsciiHexDigit(c))
                {
                    digitCount++;

                    // ShowLastByte copies the last byte as is, so its length must be limited.
                    if (digitCount > MaxDigitsPerByte)
                    {
                        return false;
                    }
                }
                else if (c is ':' or '-')
                {
                    if (digitCount == 0)
                    {
                        return false;
                    }

                    if (separatorCount == 0)
                    {
                        separator = c;
                    }
                    else if (c != separator)
                    {
                        return false;
                    }

                    separatorCount++;
                    digitCount = 0;
                }
                else
                {
                    return false;
                }
            }

            return digitCount > 0 && separatorCount is 5 or 7;
        }
    }
}
