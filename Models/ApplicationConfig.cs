using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthSharp.SDK.Models
{
    /// <summary>
    /// Internal class representing the application configuration for AuthSharp.
    /// </summary>
    internal class ApplicationConfig
    {
        /// <summary>
        /// Gets or sets the application ID.
        /// </summary>
        public string Id { get; set; }
        
        /// <summary>
        /// Gets or sets the SHA256 hash of the application's public key.
        /// </summary>
        public string PublicKeySha256 { get; set; }
        
        /// <summary>
        /// Gets or sets the symmetric key pair used for encrypted communication.
        /// </summary>
        public SymmetricKeyPair SymmetricSecret { get; set; }

        /// <summary>
        /// Gets or sets the application's RSA public key in byte array format.
        /// </summary>
        public byte[] PublicKey { get; set; }
    }

    /// <summary>
    /// Internal class representing a symmetric encryption key pair.
    /// </summary>
    internal class SymmetricKeyPair
    {
        /// <summary>
        /// Gets or sets the encryption key.
        /// </summary>
        public byte[] Key { get; set; }
        
        /// <summary>
        /// Gets or sets the initialization vector (IV).
        /// </summary>
        public byte[] IV { get; set; }
    }
}
