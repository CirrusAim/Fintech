using System.Security.Cryptography;

namespace OnyxPaymentSystem.Security
{
    public interface IHSMService
    {
        Task<byte[]> GenerateKeyAsync(string keyId);
        Task<byte[]> GetKeyAsync(string keyId);
        Task<byte[]> RotateKeyAsync(string keyId);
        Task<byte[]> SignDataAsync(byte[] data, string keyId);
        Task<bool> VerifySignatureAsync(byte[] data, byte[] signature, string keyId);
        Task<byte[]> EncryptAsync(byte[] data, string keyId);
        Task<byte[]> DecryptAsync(byte[] encryptedData, string keyId);
        Task<string> GenerateRandomAsync(int length);
        Task<bool> ValidateKeyAsync(string keyId);
    }
} 