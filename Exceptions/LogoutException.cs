using System;

namespace AuthSharp.SDK.Exceptions
{
    /// <summary>
    /// Exception thrown when the logout operation fails.
    /// </summary>
    [Serializable]
    internal class LogoutException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the LogoutException class.
        /// </summary>
        public LogoutException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the LogoutException class with a specified error message.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        public LogoutException(string message) : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the LogoutException class with a specified error message and inner exception.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        /// <param name="innerException">The exception that is the cause of the current exception.</param>
        public LogoutException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}