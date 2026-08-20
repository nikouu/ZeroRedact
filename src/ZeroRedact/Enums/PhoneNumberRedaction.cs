namespace ZeroRedact
{
    /// <summary>
    /// Defines the different types of redactions that can be applied to a phone number.
    /// </summary>
    public enum PhoneNumberRedaction
    {
        /// <summary>
        /// The phone number is redacted.
        /// </summary>
        /// <remarks>
        /// Example: "212-456-7890" becomes "************"</remarks>
        All,

        /// <summary>
        /// The phone number is redacted with a fixed length.
        /// </summary>
        /// <remarks>Example: "212-456-7890" becomes "********"</remarks> 
        FixedLength,

        /// <summary>
        /// The phone number is redacted, preserving symbols.
        /// </summary>
        /// <remarks>Example: "212-456-7890" becomes "***-***-****"</remarks> 
        Full,

        /// <summary>
        /// The last four digits of the phone number are shown, all other digits are redacted.
        /// </summary>
        /// <remarks>
        /// Example: "212-456-7890" becomes "***-***-7890".
        /// <para>
        /// A phone number with exactly four digits is shown in full, as those four digits are the
        /// "last four". With fewer than four digits the "last four" cannot exist, so the input is
        /// treated as invalid and every digit is redacted (non-digit characters are preserved),
        /// e.g. "911" becomes "***"
        /// </para>
        /// </remarks>
        ShowLastFour
    }
}
