// Copyright (c) Microsoft. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using Microsoft.Extensions.Configuration;
using System;
using System.Text.RegularExpressions;

namespace PartsUnlimited.Security
{
    public static class SecureConfigurationHelper
    {
        private static readonly Regex KeyVaultPattern = new Regex(@"@Microsoft\.KeyVault\(SecretUri=([^)]+)\)", RegexOptions.Compiled);

        public static string GetSecureValue(IConfiguration configuration, string key)
        {
            var value = configuration[key];
            
            if (string.IsNullOrEmpty(value))
            {
                return value;
            }

            // Check if it's a Key Vault reference
            var match = KeyVaultPattern.Match(value);
            if (match.Success)
            {
                // In production, this would resolve the Key Vault secret
                // For now, return a placeholder to indicate secure configuration
                return "[SECURE_VALUE_FROM_KEYVAULT]";
            }

            return value;
        }

        public static bool IsSecureReference(string value)
        {
            return !string.IsNullOrEmpty(value) && KeyVaultPattern.IsMatch(value);
        }
    }
}