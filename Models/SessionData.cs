using System;
using System.Collections.Generic;
using System.Text;

namespace AuthSharp.SDK.Models
{
    /// <summary>
    /// Internal class representing session authentication data.
    /// </summary>
    internal class SessionData
    {
        /// <summary>
        /// Gets or sets the unique session identifier.
        /// </summary>
        public string SessionId { get; set; }
        
        /// <summary>
        /// Gets or sets the session authentication token.
        /// </summary>
        public string SessionToken { get; set; }
    }
}
