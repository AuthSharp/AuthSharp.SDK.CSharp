using System;

namespace AuthSharp.SDK.Exceptions
{
    /// <summary>
    /// Exception thrown when fetching an application variable fails.
    /// </summary>
    [Serializable]
    internal class ApplicationVariableFetchException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the ApplicationVariableFetchException class.
        /// </summary>
        public ApplicationVariableFetchException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the ApplicationVariableFetchException class with a specified error message.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        public ApplicationVariableFetchException(string message) : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the ApplicationVariableFetchException class with a specified error message and inner exception.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        /// <param name="innerException">The exception that is the cause of the current exception.</param>
        public ApplicationVariableFetchException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}