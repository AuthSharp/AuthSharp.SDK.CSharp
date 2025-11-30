using System;
#if !NET8_0_OR_GREATER
using System.Runtime.Serialization;
#endif

namespace AuthSharp.SDK.Exceptions
{
    /// <summary>
    /// Exception thrown when creating a secure session with the server fails.
    /// </summary>
#if !NET8_0_OR_GREATER
    [Serializable]
#endif
    internal class SessionCreationException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the SessionCreationException class.
        /// </summary>
        public SessionCreationException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the SessionCreationException class with a specified error message.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        public SessionCreationException(string message) : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the SessionCreationException class with a specified error message and inner exception.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        /// <param name="innerException">The exception that is the cause of the current exception.</param>
        public SessionCreationException(string message, Exception innerException) : base(message, innerException)
        {
        }

#if !NET8_0_OR_GREATER
        /// <summary>
        /// Initializes a new instance of the SessionCreationException class with serialized data.
        /// </summary>
        /// <param name="info">The SerializationInfo that holds the serialized object data.</param>
        /// <param name="context">The StreamingContext that contains contextual information.</param>
        protected SessionCreationException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
#endif
    }
}