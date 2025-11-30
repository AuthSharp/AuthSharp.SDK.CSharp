using System;

namespace AuthSharp.SDK.Exceptions
{
    /// <summary>
    /// Exception thrown when redeeming or activating a license fails.
    /// </summary>
    [Serializable]
    internal class LicenseRedemptionException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the LicenseRedemptionException class.
        /// </summary>
        public LicenseRedemptionException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the LicenseRedemptionException class with a specified error message.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        public LicenseRedemptionException(string message) : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the LicenseRedemptionException class with a specified error message and inner exception.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        /// <param name="innerException">The exception that is the cause of the current exception.</param>
        public LicenseRedemptionException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}