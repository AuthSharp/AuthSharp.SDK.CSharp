using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthSharp.SDK.Exceptions
{
    /// <summary>
    /// Exception thrown when an invalid key is provided.
    /// </summary>
    internal class InvalidKeyException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the InvalidKeyException class with a specified error message.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        public InvalidKeyException(string message) : base(message) { }
    }
}
