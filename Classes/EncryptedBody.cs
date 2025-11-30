using AuthSharp.SDK.Models;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace AuthSharp.SDK.Classes
{
    /// <summary>
    /// Internal class for handling encrypted request and response bodies.
    /// Provides methods for encrypting, decrypting, and managing encrypted data payloads.
    /// </summary>
    internal class EncryptedBody
    {
        /// <summary>
        /// Gets a value indicating whether this body is encrypted.
        /// </summary>
        public bool IsEncrypted => true;
        
        /// <summary>
        /// Gets or sets the encrypted payload as a Base64-encoded string.
        /// </summary>
        public string Payload { get; set; }

        [JsonIgnore]
        private JObject data = new JObject();

        [JsonIgnore]
        private SymmetricKeyPair keyPair;

        /// <summary>
        /// Initializes a new instance of the EncryptedBody class.
        /// </summary>
        public EncryptedBody() { }

        /// <summary>
        /// Initializes a new instance of the EncryptedBody class with a symmetric key pair.
        /// </summary>
        /// <param name="_keypair">The symmetric key pair to use for encryption/decryption.</param>
        public EncryptedBody(SymmetricKeyPair _keypair)
        {
            keyPair = _keypair;
        }

        /// <summary>
        /// Initializes a new instance of the EncryptedBody class with a symmetric key pair and initial data object.
        /// </summary>
        /// <param name="_keypair">The symmetric key pair to use for encryption/decryption.</param>
        /// <param name="obj">The object to initialize the body data with.</param>
        public EncryptedBody(SymmetricKeyPair _keypair, object obj)
        {
            keyPair = _keypair;
            data = JObject.FromObject(obj);
        }

        /// <summary>
        /// Sets the symmetric key pair used for encryption and decryption.
        /// </summary>
        /// <param name="_keypair">The symmetric key pair to use.</param>
        public void SetKeyPair(SymmetricKeyPair _keypair)
        {
            keyPair = _keypair;
        }

        /// <summary>
        /// Decrypts the current Payload and loads it into the internal data object.
        /// </summary>
        public void Decrypt()
        {
            var encryptedBytes = Convert.FromBase64String(Payload);
            var decryptedBytes = Encryption.Aes_Decrypt(encryptedBytes, keyPair);
            var decryptedString = Encoding.UTF8.GetString(decryptedBytes);
            data = JObject.Parse(decryptedString);
        }

        /// <summary>
        /// Retrieves a value from the decrypted data by key.
        /// </summary>
        /// <typeparam name="T">The type to deserialize the value to.</typeparam>
        /// <param name="key">The key of the value to retrieve.</param>
        /// <returns>The value cast to type T, or default(T) if the key doesn't exist.</returns>
        public T GetValue<T>(string key)
        {
            if (data.ContainsKey(key))
            {
                return data[key].ToObject<T>();
            }
            else
            {
                return default(T);
            }
        }

        /// <summary>
        /// Adds a JToken value to the encrypted body data.
        /// </summary>
        /// <param name="key">The key to store the value under.</param>
        /// <param name="value">The JToken value to add.</param>
        public void Add(string key, JToken value)
        {
            data.Add(key, value);
        }

        /// <summary>
        /// Adds an object to the encrypted body data as a JObject.
        /// </summary>
        /// <typeparam name="T">The type of the object to add.</typeparam>
        /// <param name="key">The key to store the object under.</param>
        /// <param name="value">The object to add.</param>
        public void AddObject<T>(string key, T value)
        {
            var obj = JObject.FromObject(value);
            data.Add(key, obj);
        }

        /// <summary>
        /// Adds a value to the encrypted body data as a JToken.
        /// </summary>
        /// <typeparam name="T">The type of the value to add.</typeparam>
        /// <param name="key">The key to store the value under.</param>
        /// <param name="value">The value to add.</param>
        public void AddToken<T>(string key, T value)
        {
            var token = JToken.FromObject(value);
            data.Add(key, token);
        }

        /// <summary>
        /// Removes a value from the encrypted body data by key.
        /// </summary>
        /// <param name="key">The key of the value to remove.</param>
        public void Remove(string key)
        {
            data.Remove(key);
        }

        /// <summary>
        /// Retrieves a JToken value from the decrypted data by key.
        /// </summary>
        /// <param name="key">The key of the value to retrieve.</param>
        /// <returns>The JToken value, or null if the key doesn't exist.</returns>
        public JToken GetValue(string key)
        {
            if (data.ContainsKey(key))
            {
                return data[key];
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Encrypts the internal data and returns it as a JSON string.
        /// </summary>
        /// <returns>A JSON string containing the encrypted payload.</returns>
        public string ToEncryptedBody()
        {
            var v = data.ToString(Newtonsoft.Json.Formatting.None);
            var bytes = Encoding.UTF8.GetBytes(v);
            var encrypted = Convert.ToBase64String(Encryption.Aes_Encrypt(bytes, keyPair));

            var obj = new JObject();
            obj.Add("IsEncrypted", IsEncrypted);
            obj.Add("Payload", encrypted);
            return obj.ToString(Newtonsoft.Json.Formatting.None);
        }

        /// <summary>
        /// Loads and decrypts data from an encrypted body JSON string.
        /// </summary>
        /// <param name="encryptedBody">The encrypted body JSON string to load.</param>
        /// <exception cref="FormatException">Thrown when the encrypted body format is invalid.</exception>
        public void LoadFromEncryptedBody(string encryptedBody)
        {
            var obj = JObject.Parse(encryptedBody);
            if (obj.ContainsKey("IsEncrypted") && obj.ContainsKey("Payload"))
            {
                var payload = obj["Payload"].ToString();
                var encryptedBytes = Convert.FromBase64String(payload);
                var decryptedBytes = Encryption.Aes_Decrypt(encryptedBytes, keyPair);
                var decryptedString = Encoding.UTF8.GetString(decryptedBytes);
                data = JObject.Parse(decryptedString);
            }
            else
            {
                throw new FormatException("Invalid encrypted body format.");
            }
        }

        /// <summary>
        /// Converts the decrypted data to the specified type.
        /// </summary>
        /// <typeparam name="T">The type to convert the data to.</typeparam>
        /// <returns>The deserialized object of type T.</returns>
        public T ToObject<T>()
        {
            return data.ToObject<T>();
        }
    }
}
