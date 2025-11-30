using AuthSharp.SDK.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AuthSharp.SDK.Classes
{
    /// <summary>
    /// Represents the result of a user login attempt.
    /// </summary>
    public class LoginResult
    {
        /// <summary>
        /// Gets or sets the login result status.
        /// </summary>
        public Enums.LoginResults Result { get; set; }
        /// <summary>
        /// If the login succeeded, contains the user data.
        /// </summary>
        public User UserData { get; set; }
        /// <summary>
        /// If the login failed because the user is blacklisted, contains the reason.
        /// </summary>
        public string BlacklistReason { get; set; }
        
        /// <summary>
        /// If the login failed because the user is blacklisted, contains the expiry date (null if permanent).
        /// </summary>
        public DateTime? BlacklistExpiry { get; set; }
    }
}
