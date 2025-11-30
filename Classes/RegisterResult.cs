using System;
using System.Collections.Generic;
using System.Text;

namespace AuthSharp.SDK.Classes
{
    /// <summary>
    /// Represents the result of a user registration attempt.
    /// </summary>
    public class RegisterResult
    {
        /// <summary>
        /// Gets or sets the registration result status.
        /// </summary>
        public Enums.RegisterResults Result { get; set; }
        
        /// <summary>
        /// Gets or sets a message describing the registration result.
        /// </summary>
        public string Message { get; set; }
        
        /// <summary>
        /// If the registration failed because the HWID is blacklisted, contains the reason.
        /// </summary>
        public string BlacklistReason { get; set; }
        
        /// <summary>
        /// If the registration failed because the HWID is blacklisted, contains the expiry date (null if permanent).
        /// </summary>
        public DateTime? BlacklistExpiry { get; set; }
    }
}
