using System;
#if !NET8_0_OR_GREATER
using System.Runtime.Serialization;
#endif

namespace AuthSharp.SDK.Exceptions
{
    /// <summary>
    /// Exception thrown when a user registration operation fails.
    /// </summary>
#if !NET8_0_OR_GREATER
    [Serializable]
#endif
    internal class UserRegistrationException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the UserRegistrationException class.
        /// </summary>
        public UserRegistrationException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the UserRegistrationException class with a specified error message.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        public UserRegistrationException(string message) : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the UserRegistrationException class with a specified error message and inner exception.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        /// <param name="innerException">The exception that is the cause of the current exception.</param>
        public UserRegistrationException(string message, Exception innerException) : base(message, innerException)
        {
        }

#if !NET8_0_OR_GREATER
        /// <summary>
        /// Initializes a new instance of the UserRegistrationException class with serialized data.
        /// </summary>
        /// <param name="info">The SerializationInfo that holds the serialized object data.</param>
        /// <param name="context">The StreamingContext that contains contextual information.</param>
        protected UserRegistrationException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
#endif
    }
}