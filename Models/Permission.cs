using System;
using System.Collections.Generic;
using System.Text;

namespace AuthSharp.SDK.Models
{
    /// <summary>
    /// Represents a permission that controls access to application features or resources.
    /// </summary>
    public class Permission
    {
        /// <summary>
        /// Gets or sets the unique identifier of the permission.
        /// </summary>
        public string Id { get; set; }
        
        /// <summary>
        /// Gets or sets the ID of the application this permission belongs to.
        /// </summary>
        public string ApplicationId { get; set; }
        
        /// <summary>
        /// Gets or sets the name of the permission.
        /// </summary>
        public string Name { get; set; }
    }
}
