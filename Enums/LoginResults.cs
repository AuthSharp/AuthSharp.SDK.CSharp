using System;
using System.Collections.Generic;
using System.Text;

namespace AuthSharp.SDK.Enums
{
    /// <summary>
    /// Represents the possible outcomes of a login attempt.
    /// </summary>
    public enum LoginResults
    {
        /// <summary>
        /// Login was successful.
        /// </summary>
        Success,
        
        /// <summary>
        /// The provided credentials were invalid.
        /// </summary>
        InvalidCredentials,
        
        /// <summary>
        /// The user account has been blacklisted.
        /// </summary>
        Userblacklisted,
        
        /// <summary>
        /// Indicates that the fingerprint mismatched and the hwid lock is enabled.
        /// </summary>
        FingerprintMismatch,
    }
}
