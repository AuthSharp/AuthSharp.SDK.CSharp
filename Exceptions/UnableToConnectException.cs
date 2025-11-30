using System;
using System.Collections.Generic;
using System.Text;

namespace AuthSharp.SDK.Exceptions
{
    /// <summary>
    /// Exception thrown when unable to establish a connection to the AuthSharp server.
    /// </summary>
    internal class UnableToConnectException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the UnableToConnectException class with a default error message.
        /// </summary>
        public UnableToConnectException() : base("Unable to connect to Authentication server. Please check your internet connection and try again.") { }
        
        /// <summary>
        /// Initializes a new instance of the UnableToConnectException class with a specified error message.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        public UnableToConnectException(string message) : base(message) { }
    }
}
