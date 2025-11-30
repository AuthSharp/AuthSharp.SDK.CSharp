using System;
using System.Collections.Generic;
using System.Text;

namespace AuthSharp.SDK.Enums
{
    /// <summary>
    /// Represents the possible outcomes of a user registration attempt.
    /// </summary>
    public enum RegisterResults
    {
        /// <summary>
        /// Registration was successful.
        /// </summary>
        Success,
        
        /// <summary>
        /// The chosen username is already in use.
        /// </summary>
        UsernameTaken,
        
        /// <summary>
        /// The username does not meet validation requirements.
        /// </summary>
        UsernameInvalid,
        
        /// <summary>
        /// The password does not meet minimum strength requirements.
        /// </summary>
        PasswordTooWeak,
        
        /// <summary>
        /// The password exceeds the maximum allowed length.
        /// </summary>
        PasswordTooLong,
        
        /// <summary>
        /// The username is invalid.
        /// </summary>
        InvalidUsername,
        
        /// <summary>
        /// Registration failed for an unspecified reason.
        /// </summary>
        Failed,
        
        /// <summary>
        /// A license key is required for registration.
        /// </summary>
        LicenseRequired,
        
        /// <summary>
        /// The provided license key is invalid or unusable.
        /// </summary>
        InvalidLicense,
        
        /// <summary>
        /// The hardware ID is associated with a blacklisted user.
        /// </summary>
        HwidBlacklisted
    }
}
