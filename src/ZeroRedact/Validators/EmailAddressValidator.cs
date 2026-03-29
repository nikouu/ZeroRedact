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

            
            var finalDotIndex = email.LastIndexOf('.');
            if (finalDotIndex == -1)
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
