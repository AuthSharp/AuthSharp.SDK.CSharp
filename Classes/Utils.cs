using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Crypto.Parameters;

namespace AuthSharp.SDK.Classes
{
    /// <summary>
    /// Internal utility class providing helper methods for JSON parsing and cryptography.
    /// </summary>
    internal static class Utils
    {
        /// <summary>
        /// Attempts to parse a string as a JSON object.
        /// </summary>
        /// <param name="text">The string to parse.</param>
        /// <param name="jobj">The parsed JObject if successful, null otherwise.</param>
        /// <returns>True if parsing succeeded, false otherwise.</returns>
        public static bool TryParseJObject(this string text, out JObject jobj)
        {
			try
			{
                var parsed = JObject.Parse(text);
                jobj = parsed;
                return true;
            }
			catch (Exception)
			{
                jobj = null;
                return false;
            }
        }

        /// <summary>
        /// Creates an RSA instance from a Subject Public Key Info (SPKI) byte array.
        /// </summary>
        /// <param name="subjectPublicKeyInfo">The SPKI byte array containing the public key.</param>
        /// <returns>An RSA instance initialized with the public key.</returns>
        public static RSA CreateRsaFromSubjectPublicKeyInfo(byte[] subjectPublicKeyInfo)
        {
            var key = (RsaKeyParameters)PublicKeyFactory.CreateKey(subjectPublicKeyInfo);

            var rsaParams = DotNetUtilities.ToRSAParameters(key);

            var rsa = new RSACryptoServiceProvider();
            rsa.ImportParameters(rsaParams);
            return rsa;
        }
    }
}
