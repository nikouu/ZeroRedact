namespace ZeroRedact.Validators
{
    internal static class EmailAddressValidator
    {
        public static bool IsValidForRedaction(ReadOnlySpan<char> email)
        {
            var finalAtIndex = email.LastIndexOf('@');
            if (finalAtIndex < 1)
            {
                return false;
            }

            // The final dot must sit in the domain. A dotless domain lets ShowFirstCharacters
            // copy from inside the username instead of the TLD.
            var finalDotIndex = email.LastIndexOf('.');
            if (finalDotIndex < finalAtIndex)
            {
                return false;
            }

            if (email.Contains("..".AsSpan(), StringComparison.Ordinal))
            {
                return false;
            }

            var usernameLength = finalAtIndex;
            var domainLength = email.Length - finalAtIndex - 1;

            if (usernameLength == 0 || domainLength <= 1)
            {
                return false;
            }

            return true;
        }
    }
}
