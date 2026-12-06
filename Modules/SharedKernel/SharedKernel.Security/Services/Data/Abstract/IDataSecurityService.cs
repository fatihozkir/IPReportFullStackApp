namespace SharedKernel.Security.Services.Data.Abstract
{
    /// <summary>
    /// The contract which defines the data encryption and decryption operations
    /// </summary>
    public interface IDataSecurityService
    {
        /// <summary>
        /// Contract for encrypting the provided plain text and associated data.
        /// </summary>
        /// <param name="plainText"></param>
        /// <param name="associatedData"></param>
        /// <returns></returns>
        string Encrypt(string plainText, string associatedData);

        /// <summary>
        /// Contract for decrypting the provided encrypted payload and associated data.
        /// </summary>
        /// <param name="encryptedPayload"></param>
        /// <param name="associatedData"></param>
        /// <returns></returns>
        string Decrypt(string encryptedPayload, string associatedData);
    }
}
