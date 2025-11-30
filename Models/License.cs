using System;
using System.Collections.Generic;
using System.Text;

namespace AuthSharp.SDK.Models
{
    /// <summary>
    /// Represents a license key and its associated properties.
    /// </summary>
    public class License
    {
        /// <summary>
        /// Gets or sets the license key string.
        /// </summary>
        public string Key { get; set; }
        
        /// <summary>
        /// Gets or sets the ID of the user who owns this license.
        /// </summary>
        public string UserId { get; set; }
        
        /// <summary>
        /// Gets or sets the date and time when the license was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }
        
        /// <summary>
        /// Gets or sets the date and time when the license was first used.
        /// </summary>
        public DateTime? UsedAt { get; set; }
        
        /// <summary>
        /// Gets or sets the date and time when the license expires.
        /// </summary>
        public DateTime? ExpiresAt { get; set; }
        
        /// <summary>
        /// Gets or sets the duration of the license validity period.
        /// </summary>
        public TimeSpan Duration { get; set; }
        
        /// <summary>
        /// Gets or sets whether the license is currently active.
        /// </summary>
        public bool IsActive { get; set; }
        
        /// <summary>
        /// Gets or sets whether the license is frozen (temporarily disabled).
        /// </summary>
        public bool IsFrozen { get; set; }

        /// <summary>
        /// Gets whether the license has expired based on the current UTC time.
        /// </summary>
        public bool IsExpired => DateTime.UtcNow > ExpiresAt;
        
        /// <summary>
        /// Gets or sets the list of permissions granted by this license.
        /// </summary>
        public List<Permission> Permissions { get; set; } = new List<Permission>();
    }
}
