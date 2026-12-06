using Microsoft.Extensions.Options;
using Moq;
using SharedKernel.Security.Options.Security;
using SharedKernel.Security.Services.Data.Abstract;
using SharedKernel.Security.Services.Data.Concretes;
using System.Security.Cryptography;

namespace SharedKernel.Security.Test.Services.Data
{
    public class DataSecurityServiceTests
    {
        protected readonly Mock<IOptions<DataSecurityOption>> _dataSecurityOptionsMock;
        protected readonly IDataSecurityService _dataSecurityService;

        public DataSecurityServiceTests()
        {
            _dataSecurityOptionsMock = new Mock<IOptions<DataSecurityOption>>();

            _dataSecurityOptionsMock
                .SetupGet(x => x.Value)
                .Returns(new DataSecurityOption
                {
                    KeyBase64 = "whk371+BcymISYQtMR366QtABjnpNWqJnvTai/nOxuE="
                });

            _dataSecurityService = new DataSecurityService(_dataSecurityOptionsMock.Object);
        }

        public class EncryptTests : DataSecurityServiceTests
        {
            [Theory]
            [InlineData(null)]
            [InlineData("")]
            [InlineData(" ")]
            public void WhenPlainTextIsNullOrWhiteSpace_ShouldThrowArgumentException(string? plainText)
            {
                var exception = Assert.ThrowsAny<ArgumentException>(() => _dataSecurityService.Encrypt(plainText, "report-encryption-context"));
                Assert.Equal("plainText", exception.ParamName);
            }

            [Theory]
            [InlineData(null)]
            [InlineData("")]
            [InlineData(" ")]
            public void WhenAssociatedDataIsNullOrWhiteSpace_ShouldThrowArgumentException(string? associatedData)
            {
                var exception = Assert.ThrowsAny<ArgumentException>(() => _dataSecurityService.Encrypt("Fatih is testing this :)", associatedData!));
                Assert.Equal("associatedData", exception.ParamName);
            }
        }

        public class DecryptTests : DataSecurityServiceTests
        {
            private const string AssociatedData = "report-encryption-context";

            [Theory]
            [InlineData(null)]
            [InlineData("")]
            [InlineData(" ")]
            public void WhenEncryptedPayloadIsNullOrWhiteSpace_ShouldThrowArgumentException(string? encryptedPayload)
            {
                var exception = Assert.ThrowsAny<ArgumentException>(() => _dataSecurityService.Decrypt(encryptedPayload!, AssociatedData));

                Assert.Equal("encryptedPayload", exception.ParamName);
            }

            [Theory]
            [InlineData(null)]
            [InlineData("")]
            [InlineData(" ")]
            public void WhenAssociatedDataIsNullOrWhiteSpace_ShouldThrowArgumentException(string? associatedData)
            {
                var encryptedPayload = _dataSecurityService.Encrypt("Fatih is testing this :)", AssociatedData);

                var exception = Assert.ThrowsAny<ArgumentException>(() => _dataSecurityService.Decrypt(encryptedPayload, associatedData!));

                Assert.Equal("associatedData", exception.ParamName);
            }

            [Fact]
            public void WhenPayloadIsValid_ShouldReturnOriginalPlainText()
            {
                string plainText = "Fatih is testing this";

                var encryptedPayload = _dataSecurityService.Encrypt(plainText, AssociatedData);

                var decryptedText = _dataSecurityService.Decrypt(encryptedPayload, AssociatedData);

                Assert.Equal(plainText, decryptedText);
            }

            [Fact]
            public void WhenPayloadDoesNotHaveFourSections_ShouldThrowArgumentException()
            {
                string invalidPayload = "v1.invalid.payload";

                var exception = Assert.Throws<ArgumentException>(() => _dataSecurityService.Decrypt(invalidPayload, AssociatedData));

                Assert.Contains("Expected 4 dot-separated sections", exception.Message);
            }

            [Fact]
            public void WhenPayloadVersionIsNotSupported_ShouldThrowNotSupportedException()
            {
                string plainText = "Fatih is testing this";
                var encryptedPayload = _dataSecurityService.Encrypt(plainText, AssociatedData);

                var payloadParts = encryptedPayload.Split('.');
                payloadParts[0] = "v2";

                var unsupportedPayload = string.Join(".", payloadParts);

                Assert.Throws<NotSupportedException>(() => _dataSecurityService.Decrypt(unsupportedPayload, AssociatedData));
            }

            [Fact]
            public void WhenAssociatedDataDoesNotMatch_ShouldThrowCryptographicException()
            {
                string plainText = "Fatih is testing this";
                var encryptedPayload = _dataSecurityService.Encrypt(plainText, AssociatedData);

                Assert.Throws<AuthenticationTagMismatchException>(() => _dataSecurityService.Decrypt(encryptedPayload, "different-encryption-context"));
            }

            [Fact]
            public void WhenCipherTextIsModified_ShouldThrowCryptographicException()
            {
                string plainText = "Fatih is testing this";
                var encryptedPayload = _dataSecurityService.Encrypt(plainText, AssociatedData);

                var payloadParts = encryptedPayload.Split('.');
                var cipherTextBytes = Convert.FromBase64String(payloadParts[3]);

                cipherTextBytes[0] ^= 1;
                payloadParts[3] = Convert.ToBase64String(cipherTextBytes);

                var modifiedPayload = string.Join(".", payloadParts);

                Assert.Throws<AuthenticationTagMismatchException>(() => _dataSecurityService.Decrypt(modifiedPayload, AssociatedData));
            }
        }
    }
}
