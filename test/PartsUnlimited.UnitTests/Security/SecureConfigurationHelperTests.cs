// Copyright (c) Microsoft. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using Microsoft.Extensions.Configuration;
using NSubstitute;
using PartsUnlimited.Security;
using Xunit;

namespace PartsUnlimited.UnitTests.Security
{
    public class SecureConfigurationHelperTests
    {
        [Fact]
        public void GetSecureValue_KeyVaultReference_ReturnsPlaceholder()
        {
            var config = Substitute.For<IConfiguration>();
            config["test:key"].Returns("@Microsoft.KeyVault(SecretUri=https://vault.vault.azure.net/secrets/test/)");

            var result = SecureConfigurationHelper.GetSecureValue(config, "test:key");

            Assert.Equal("[SECURE_VALUE_FROM_KEYVAULT]", result);
        }

        [Fact]
        public void GetSecureValue_RegularValue_ReturnsValue()
        {
            var config = Substitute.For<IConfiguration>();
            config["test:key"].Returns("regular-value");

            var result = SecureConfigurationHelper.GetSecureValue(config, "test:key");

            Assert.Equal("regular-value", result);
        }

        [Fact]
        public void IsSecureReference_KeyVaultReference_ReturnsTrue()
        {
            var value = "@Microsoft.KeyVault(SecretUri=https://vault.vault.azure.net/secrets/test/)";

            var result = SecureConfigurationHelper.IsSecureReference(value);

            Assert.True(result);
        }

        [Fact]
        public void IsSecureReference_RegularValue_ReturnsFalse()
        {
            var value = "regular-value";

            var result = SecureConfigurationHelper.IsSecureReference(value);

            Assert.False(result);
        }

        [Fact]
        public void IsSecureReference_NullOrEmpty_ReturnsFalse()
        {
            Assert.False(SecureConfigurationHelper.IsSecureReference(null));
            Assert.False(SecureConfigurationHelper.IsSecureReference(""));
            Assert.False(SecureConfigurationHelper.IsSecureReference(" "));
        }
    }
}