using System;

namespace AuthSharp.SDK.Exceptions
{
    /// <summary>
    /// Exception thrown when fetching licenses from the server fails.
    /// </summary>
    [Serializable]
    internal class LicenseFetchException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the LicenseFetchException class.
        /// </summary>
        public LicenseFetchException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the LicenseFetchException class with a specified error message.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        public LicenseFetchException(string message) : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the LicenseFetchException class with a specified error message and inner exception.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        /// <param name="innerException">The exception that is the cause of the current exception.</param>
        public LicenseFetchException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}