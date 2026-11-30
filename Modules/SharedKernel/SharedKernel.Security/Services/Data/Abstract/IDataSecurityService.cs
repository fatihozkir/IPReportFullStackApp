namespace SharedKernel.Security.Services.Data.Abstract
{
    public interface IDataSecurityService
    {
        string Encrypt(string plainText, string associatedData);
        string Decrypt(string encryptedPayload, string associatedData);
    }
}
