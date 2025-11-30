using System;

namespace AuthSharp.SDK.Exceptions
{
    /// <summary>
    /// Exception thrown when a password change operation fails.
    /// </summary>
    public class PasswordChangeException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the PasswordChangeException class with a specified error message.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        public PasswordChangeException(string message) : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the PasswordChangeException class with a specified error message and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        /// <param name="innerException">The exception that is the cause of the current exception.</param>
        public PasswordChangeException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}

