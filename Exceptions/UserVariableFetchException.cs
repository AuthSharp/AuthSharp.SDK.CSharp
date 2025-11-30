using System;

namespace AuthSharp.SDK.Exceptions
{
    /// <summary>
    /// Exception thrown when fetching a user variable fails.
    /// </summary>
    [Serializable]
    internal class UserVariableFetchException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the UserVariableFetchException class.
        /// </summary>
        public UserVariableFetchException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the UserVariableFetchException class with a specified error message.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        public UserVariableFetchException(string message) : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the UserVariableFetchException class with a specified error message and inner exception.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        /// <param name="innerException">The exception that is the cause of the current exception.</param>
        public UserVariableFetchException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}