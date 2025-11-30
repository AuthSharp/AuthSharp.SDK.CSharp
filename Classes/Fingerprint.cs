using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Management;
using System.Runtime.InteropServices;
#if NET5_0_OR_GREATER
using System.Runtime.Versioning;
#endif

namespace AuthSharp.SDK.Classes
{
    /// <summary>
    /// Internal class for generating hardware-based system fingerprints.
    /// </summary>
    internal static class Fingerprint
    {
        /// <summary>
        /// Retrieves the CPU processor ID. Windows-only.
        /// </summary>
        /// <returns>The CPU processor ID as a string.</returns>
#if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows")]
#endif
        public static string GetCPU()
        {
            return QueryWMI("Win32_Processor", "ProcessorId");
        }

        /// <summary>
        /// Retrieves the motherboard serial number. Windows-only.
        /// </summary>
        /// <returns>The motherboard serial number as a string.</returns>
#if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows")]
#endif
        public static string GetMotherboard()
        {
            return QueryWMI("Win32_BaseBoard", "SerialNumber");
        }

        /// <summary>
        /// Retrieves the BIOS serial number. Windows-only.
        /// </summary>
        /// <returns>The BIOS serial number as a string.</returns>
#if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows")]
#endif
        public static string GetBIOS()
        {
            return QueryWMI("Win32_BIOS", "SerialNumber");
        }

        /// <summary>
        /// Retrieves the physical disk serial number. Windows-only.
        /// </summary>
        /// <returns>The disk serial number as a string.</returns>
#if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows")]
#endif
        public static string GetDisk()
        {
            return QueryWMI("Win32_PhysicalMedia", "SerialNumber");
        }

        /// <summary>
        /// Retrieves the GPU PNP device ID. Windows-only.
        /// </summary>
        /// <returns>The GPU device ID as a string.</returns>
#if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows")]
#endif
        public static string GetGPU()
        {
            return QueryWMI("Win32_VideoController", "PNPDeviceID");
        }

        /// <summary>
        /// Generates a unique system fingerprint by combining hardware identifiers.
        /// On Windows, uses WMI to gather hardware information. On other platforms, uses a fallback method.
        /// </summary>
        /// <returns>A SHA256 hash of the combined hardware identifiers.</returns>
        public static string GetSystemFingerprint()
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                string combined = $"{GetCPU()}|{GetMotherboard()}|{GetBIOS()}|{GetDisk()}|{GetGPU()}";
                return Encryption.CalculateSHA256(combined);
            }
            else
            {
                // Fallback for non-Windows platforms (Linux, macOS, etc.)
                return GetCrossPlatformFingerprint();
            }
        }

        /// <summary>
        /// Generates a cross-platform fingerprint using available system information.
        /// </summary>
        /// <returns>A SHA256 hash of the system fingerprint.</returns>
        private static string GetCrossPlatformFingerprint()
        {
            var components = new List<string>
            {
                Environment.MachineName ?? "unknown",
                Environment.ProcessorCount.ToString(),
                RuntimeInformation.OSDescription ?? "unknown",
                RuntimeInformation.OSArchitecture.ToString(),
                RuntimeInformation.ProcessArchitecture.ToString(),
                Environment.UserName ?? "unknown",
                Environment.SystemDirectory ?? "unknown"
            };

            // Try to get additional identifiers on non-Windows systems
            try
            {
                // On Linux/macOS, we can use machine ID files if available
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                {
                    if (System.IO.File.Exists("/etc/machine-id"))
                    {
                        components.Add(System.IO.File.ReadAllText("/etc/machine-id").Trim());
                    }
                    else if (System.IO.File.Exists("/var/lib/dbus/machine-id"))
                    {
                    components.Add(System.IO.File.ReadAllText("/var/lib/dbus/machine-id").Trim());
                    }
                }
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                {
                    // On macOS, we could use IOPlatformUUID but that requires special permissions
                    // For now, rely on the base components
                }
            }
            catch
            {
                // If we can't read system files, continue with what we have
            }

            string combined = string.Join("|", components);
            return Encryption.CalculateSHA256(combined);
        }

        /// <summary>
        /// Queries WMI for a specific hardware property. Windows-only.
        /// </summary>
        /// <param name="className">The WMI class name to query.</param>
        /// <param name="propertyName">The property name to retrieve.</param>
        /// <returns>The property value as a string, or an empty string if the query fails.</returns>
#if NET5_0_OR_GREATER
        [SupportedOSPlatform("windows")]
#endif
        private static string QueryWMI(string className, string propertyName)
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher($"SELECT {propertyName} FROM {className}"))
                {

                    foreach (var obj in searcher.Get())
                    {
                        if (obj[propertyName] != null)
                            return obj[propertyName].ToString().Trim();
                    }
                }
            }
            catch { }
            return string.Empty;
        }
    }
}
