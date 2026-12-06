using Microsoft.Extensions.Options;
using SharedKernel.Security.Options.Security;
using SharedKernel.Security.Services.Data.Abstract;
using System.Security.Cryptography;
using System.Text;

namespace SharedKernel.Security.Services.Data.Concretes
{
    /// <summary>
    /// The concrete class which implements the data encryption and decryption operations
    /// </summary>
    internal sealed class DataSecurityService : IDataSecurityService
    {
        private readonly byte[] _encryptionKey;
        private const int NONCE_SIZE_IN_BYTES = 12;
        private const int TAG_SIZE_IN_BYTES = 16;
        private const string PAYLOAD_VERSION = "v1";

        public DataSecurityService(IOptions<DataSecurityOption> dataSecurityOptions)
        {
            ArgumentNullException.ThrowIfNull(dataSecurityOptions);

            _encryptionKey = Convert.FromBase64String(dataSecurityOptions.Value.KeyBase64);
            if (_encryptionKey.Length != 32) throw new InvalidOperationException($"{nameof(dataSecurityOptions.Value.KeyBase64)} is not a valid 32 byte key");
        }

        /// <summary>
        /// Encrypts the provided plain text and associated data.
        /// </summary>
        /// <param name="plainText"></param>
        /// <param name="associatedData"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public string Encrypt(string plainText, string associatedData)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(plainText);
            ArgumentException.ThrowIfNullOrWhiteSpace(associatedData);

            var nonceBytes = RandomNumberGenerator.GetBytes(NONCE_SIZE_IN_BYTES);
            var plainTextBytes = Encoding.UTF8.GetBytes(plainText);
            var cipherTextBytes = new byte[plainTextBytes.Length];
            var associatedDataBytes = Encoding.UTF8.GetBytes(associatedData);
            byte[] tagBytes = new byte[TAG_SIZE_IN_BYTES];

            using var aesGcm = new AesGcm(_encryptionKey, TAG_SIZE_IN_BYTES);
            aesGcm.Encrypt(nonceBytes, plainTextBytes, cipherTextBytes, tagBytes, associatedDataBytes);

            var payload = $"{PAYLOAD_VERSION}.{Convert.ToBase64String(nonceBytes)}.{Convert.ToBase64String(tagBytes)}.{Convert.ToBase64String(cipherTextBytes)}";
            return payload;
        }

        /// <summary>
        /// Decrypts the provided encrypted payload and associated data.
        /// </summary>
        /// <param name="encryptedPayload"></param>
        /// <param name="associatedData"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="NotSupportedException"></exception>
        /// <exception cref="FormatException"></exception>
        public string Decrypt(string encryptedPayload, string associatedData)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(encryptedPayload);
            ArgumentException.ThrowIfNullOrWhiteSpace(associatedData);

            var payloadParts = encryptedPayload.Split('.');
            if (payloadParts.Length != 4) throw new ArgumentException($"{nameof(encryptedPayload)} invalid encrypted payload. Expected 4 dot-separated sections, currently {payloadParts?.Length}");

            if (payloadParts[0] != PAYLOAD_VERSION) throw new NotSupportedException("Encrypted payload version is not supported!");

            var nonceBytes = Convert.FromBase64String(payloadParts[1]);
            if (nonceBytes.Length != NONCE_SIZE_IN_BYTES) throw new FormatException($"{nameof(nonceBytes)} size is does not match the default {NONCE_SIZE_IN_BYTES}");

            var tagBytes = Convert.FromBase64String(payloadParts[2]);
            if (tagBytes.Length != TAG_SIZE_IN_BYTES) throw new FormatException($"{nameof(tagBytes)} size is does not match the default {TAG_SIZE_IN_BYTES}");

            var cipherTextBytes = Convert.FromBase64String(payloadParts[3]);
            if (cipherTextBytes.Length <= 0) throw new FormatException($"Encrypted payload is an empty ciphertext");

            var plainTextBytes = new byte[cipherTextBytes.Length];
            var associatedDataBytes = Encoding.UTF8.GetBytes(associatedData);

            using var aesGcm = new AesGcm(_encryptionKey, TAG_SIZE_IN_BYTES);
            aesGcm.Decrypt(nonceBytes, cipherTextBytes, tagBytes, plainTextBytes, associatedDataBytes);

            var decryptedText = Encoding.UTF8.GetString(plainTextBytes);
            return decryptedText;
        }
    }
}
