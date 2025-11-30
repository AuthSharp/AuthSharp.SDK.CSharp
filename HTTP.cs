using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using AuthSharp.SDK.Exceptions;
using RestSharp;

namespace AuthSharp.SDK
{
    /// <summary>
    /// Internal HTTP client wrapper for managing REST API communication.
    /// </summary>
    internal class HTTP : IDisposable
    {
        /// <summary>
        /// The default host URL for the AuthSharp server.
        /// </summary>
        public const string HOST = "https://api.authsharp.net";

        /// <summary>
        /// Gets or sets the REST client instance used for HTTP requests.
        /// </summary>
        public RestClient Client { get; set; } = new RestClient(HOST, options =>
        {
            options.Timeout = TimeSpan.FromSeconds(30);
            options.UserAgent = "AuthSharp.SDK/1.0";
        });

        private bool _disposed = false;

        /// <summary>
        /// Adds a default header to all HTTP requests.
        /// </summary>
        /// <param name="Name">The header name.</param>
        /// <param name="Value">The header value.</param>
        public void AddDefaultHeader(string Name, string Value)
        {
            Client.AddDefaultHeader(Name, Value);
        }

        /// <summary>
        /// Disposes of the HTTP client and releases associated resources.
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Protected implementation of Dispose pattern.
        /// </summary>
        /// <param name="disposing">Whether to dispose managed resources.</param>
        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    Client?.Dispose();
                }
                _disposed = true;
            }
        }
    }
}
