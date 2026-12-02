namespace ZeroRedact.Validators
{
    internal class PhoneNumberValidator
    {
        public static bool IsValidForRedaction(ReadOnlySpan<char> phoneNumber)
        {
            foreach (var c in phoneNumber)
            {
                // Reject every letter and every digit that is not 0-9. A surrogate can be half of one, so it is rejected too.
                if (!char.IsAsciiDigit(c) && (char.IsLetter(c) || char.IsNumber(c) || char.IsSurrogate(c)))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
