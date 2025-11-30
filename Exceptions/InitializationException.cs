using System;
using System.Collections.Generic;
using System.Text;

namespace AuthSharp.SDK.Exceptions
{
    /// <summary>
    /// Exception thrown when the AuthClient fails to initialize.
    /// </summary>
    internal class InitializationException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the InitializationException class with a specified error message.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        public InitializationException(string message) : base(message) { }
    }
}
