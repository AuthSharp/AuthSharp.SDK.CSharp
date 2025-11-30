using System;
using System.Collections.Generic;
using System.Text;

namespace AuthSharp.SDK.Exceptions
{
    /// <summary>
    /// Exception thrown when the session is unauthorized or has expired.
    /// </summary>
    [Serializable]
    internal class UnauthorizedSessionException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the UnauthorizedSessionException class with a default error message.
        /// </summary>
        public UnauthorizedSessionException() : base("Session is unauthorized or expired. Please reinitialize client and create a new session.") { }
        
        /// <summary>
        /// Initializes a new instance of the UnauthorizedSessionException class with a specified error message.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        public UnauthorizedSessionException(string message) : base(message) { }
        
        /// <summary>
        /// Initializes a new instance of the UnauthorizedSessionException class with a specified error message and inner exception.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        /// <param name="innerException">The exception that is the cause of the current exception.</param>
        public UnauthorizedSessionException(string message, Exception innerException) : base(message, innerException) { }
    }
}
