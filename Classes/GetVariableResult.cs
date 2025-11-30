using System;
using System.Collections.Generic;
using System.Text;

namespace AuthSharp.SDK.Classes
{
    /// <summary>
    /// Represents the result of retrieving an application variable.
    /// </summary>
    public class GetVariableResult
    {
        /// <summary>
        /// Gets or sets whether the variable retrieval was successful.
        /// </summary>
        public bool Success { get; set; }
        
        /// <summary>
        /// Gets or sets a message describing the result or error.
        /// </summary>
        public string Message { get; set; }
        
        /// <summary>
        /// Gets or sets the value of the requested variable.
        /// </summary>
        public string Value { get; set; }
        
        /// <summary>
        /// Gets or sets a list of permissions that the user is missing to access this variable.
        /// </summary>
        public List<string> MissingPermissions { get; set; } = new List<string>();
    }
}
