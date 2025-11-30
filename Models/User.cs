using System;
using System.Collections.Generic;
using System.Text;

namespace AuthSharp.SDK.Models
{
    /// <summary>
    /// Represents a user account with authentication and profile information.
    /// </summary>
    public class User
    {
        /// <summary>
        /// Initializes a new instance of the User class.
        /// </summary>
        public User() { }

        private AuthClient authClient;
        
        /// <summary>
        /// Initializes a new instance of the User class with an associated AuthClient.
        /// </summary>
        /// <param name="authClient">The AuthClient instance to associate with this user.</param>
        public User(AuthClient authClient)
        {
            this.authClient = authClient;
        }

        /// <summary>
        /// Sets the AuthClient instance for this user.
        /// </summary>
        /// <param name="client">The AuthClient to associate with this user.</param>
        internal void SetAuthClient(AuthClient client)
        {
            authClient = client;
        }

        /// <summary>
        /// Gets or sets the unique user identifier.
        /// </summary>
        public string Id { get; set; }
        
        /// <summary>
        /// Gets or sets the username.
        /// </summary>
        public string Username { get; set; }
        
        /// <summary>
        /// Gets or sets the hashed password.
        /// </summary>
        public string PasswordHash { get; set; }
        
        /// <summary>
        /// Gets or sets the date and time when the user account was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }
        
        /// <summary>
        /// Gets or sets the date and time of the user's last login.
        /// </summary>
        public DateTime LastLogin { get; set; }

        /// <summary>
        /// Gets or sets the user's IP address.
        /// </summary>
        public string IPAddress { get; set; }
        
        /// <summary>
        /// Gets or sets the hardware ID hash for the user's current device.
        /// </summary>
        public string HwidHash { get; set; }

        /// <summary>
        /// Gets or sets the list of historical hardware ID hashes associated with this user.
        /// </summary>
        public List<HwidHistory> HwidHashes { get; set; } = new List<HwidHistory>();

        /// <summary>
        /// Retrieves a user-specific variable from the server.
        /// </summary>
        /// <typeparam name="T">The type to deserialize the variable value to.</typeparam>
        /// <param name="variableName">The name of the variable to retrieve.</param>
        /// <returns>The value of the variable cast to type T.</returns>
        public T GetVar<T>(string variableName)
        {
            return authClient.GetUserVariable<T>(variableName);
        }

        /// <summary>
        /// Sets a user-specific variable on the server.
        /// </summary>
        /// <typeparam name="T">The type of the value to store.</typeparam>
        /// <param name="variableName">The name of the variable to set.</param>
        /// <param name="value">The value to store.</param>
        public void SetVar<T>(string variableName, T value)
        {
            authClient.SetUserVariable<T>(variableName, value);
        }

        /// <summary>
        /// Deletes a user-specific variable from the server.
        /// </summary>
        /// <param name="variableName">The name of the variable to delete.</param>
        public void DeleteVar(string variableName)
        {
            authClient.DeleteUserVariable(variableName);
        }

        /// <summary>
        /// Represents a historical hardware ID record for tracking device changes.
        /// </summary>
        public class HwidHistory
        {
            /// <summary>
            /// Gets or sets the hardware ID hash.
            /// </summary>
            public string HwidHash { get; set; }
            
            /// <summary>
            /// Gets or sets the date and time when this hardware ID was added.
            /// </summary>
            public DateTime AddedAt { get; set; } = DateTime.UtcNow;
        }
    }
}
