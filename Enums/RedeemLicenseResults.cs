using System;
using System.Collections.Generic;
using System.Text;

namespace AuthSharp.SDK.Enums
{
    /// <summary>
    /// Represents the possible outcomes of a license redemption attempt.
    /// </summary>
    public enum RedeemLicenseResults
    {
        /// <summary>
        /// The license was successfully redeemed.
        /// </summary>
        Success,
        
        /// <summary>
        /// The provided license key is invalid.
        /// </summary>
        InvalidLicense,
        
        /// <summary>
        /// The license has already been used.
        /// </summary>
        LicenseAlreadyUsed,
        
        /// <summary>
        /// The license has expired.
        /// </summary>
        LicenseExpired,
        
        /// <summary>
        /// The license has been frozen and cannot be used.
        /// </summary>
        LicenseFrozen
    }
}
