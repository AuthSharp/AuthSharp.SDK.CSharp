using System;

namespace AuthSharp.SDK.Exceptions
{
    /// <summary>
    /// Exception thrown when setting a user variable fails.
    /// </summary>
    [Serializable]
    internal class UserVariableSetException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the UserVariableSetException class.
        /// </summary>
        public UserVariableSetException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the UserVariableSetException class with a specified error message.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        public UserVariableSetException(string message) : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the UserVariableSetException class with a specified error message and inner exception.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        /// <param name="innerException">The exception that is the cause of the current exception.</param>
        public UserVariableSetException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}