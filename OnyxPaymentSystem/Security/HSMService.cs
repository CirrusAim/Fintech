using System.Security.Cryptography;
using System.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace OnyxPaymentSystem.Security
{
    public class HSMService : IHSMService
    {
        private readonly ILogger<HSMService> _logger;
        private readonly IConfiguration _configuration;
        private readonly Dictionary<string, byte[]> _keyStore = new();
        private readonly byte[] _masterKey;

        public HSMService(IConfiguration configuration, ILogger<HSMService> logger)
        {
            _configuration = configuration;
            _logger = logger;
            var masterKeyBase64 = _configuration["HSM:MasterKey"];
            if (string.IsNullOrEmpty(masterKeyBase64))
                throw new SecurityException("HSM master key not configured");
            _masterKey = Convert.FromBase64String(masterKeyBase64);
            if (_masterKey.Length != 32)
                throw new SecurityException("Invalid master key size. Expected 32 bytes.");
            InitializeKeyStore();
            _logger.LogInformation("HSM initialized with master key");
        }

        private void InitializeKeyStore()
        {
            // In a real HSM, this would be handled by the hardware
            // For simulation, we'll use the master key to derive other keys
            _keyStore["MASTER_KEY"] = _masterKey;
        }

        public async Task<bool> ValidateKeyAsync(string keyId)
        {
            return await Task.FromResult(_keyStore.ContainsKey(keyId));
        }

        public async Task<byte[]> GenerateKeyAsync(string keyId)
        {
            if (_keyStore.ContainsKey(keyId))
                return _keyStore[keyId];
            var key = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(key);
            _keyStore[keyId] = key;
            return key;
        }

        public async Task<byte[]> GetKeyAsync(string keyId)
        {
            if (_keyStore.TryGetValue(keyId, out var key))
                return key;
            // If key not found, generate it
            return await GenerateKeyAsync(keyId);
        }

        public async Task<byte[]> EncryptAsync(byte[] data, string keyId)
        {
            try
            {
                var key = await GetKeyAsync(keyId);
                using var aes = new AesGcm(key);
                var nonce = new byte[12];
                using (var rng = RandomNumberGenerator.Create())
                    rng.GetBytes(nonce);
                var tag = new byte[16];
                var ciphertext = new byte[data.Length];
                aes.Encrypt(nonce, data, ciphertext, tag);
                var result = new byte[nonce.Length + ciphertext.Length + tag.Length];
                Buffer.BlockCopy(nonce, 0, result, 0, nonce.Length);
                Buffer.BlockCopy(ciphertext, 0, result, nonce.Length, ciphertext.Length);
                Buffer.BlockCopy(tag, 0, result, nonce.Length + ciphertext.Length, tag.Length);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error encrypting data with key ID: {KeyId}", keyId);
                throw new SecurityException($"Failed to encrypt data: {ex.Message}", ex);
            }
        }

        public async Task<byte[]> DecryptAsync(byte[] encryptedData, string keyId)
        {
            try
            {
                var key = await GetKeyAsync(keyId);
                using var aes = new AesGcm(key);
                var nonce = new byte[12];
                var ciphertext = new byte[encryptedData.Length - 28];
                var tag = new byte[16];
                Buffer.BlockCopy(encryptedData, 0, nonce, 0, nonce.Length);
                Buffer.BlockCopy(encryptedData, nonce.Length, ciphertext, 0, ciphertext.Length);
                Buffer.BlockCopy(encryptedData, nonce.Length + ciphertext.Length, tag, 0, tag.Length);
                var plaintext = new byte[ciphertext.Length];
                aes.Decrypt(nonce, ciphertext, tag, plaintext);
                return plaintext;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error decrypting data with key ID: {KeyId}", keyId);
                throw new SecurityException($"Failed to decrypt data: {ex.Message}", ex);
            }
        }

        public async Task<byte[]> RotateKeyAsync(string keyId)
        {
            if (string.IsNullOrEmpty(keyId))
            {
                throw new ArgumentException("Key ID cannot be null or empty", nameof(keyId));
            }

            try
            {
                // Generate new key
                var newKey = await GenerateKeyAsync(keyId);
                
                _logger.LogInformation("Rotated key for ID: {KeyId}", keyId);
                return newKey;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error rotating key for ID: {KeyId}", keyId);
                throw new SecurityException($"Failed to rotate key: {ex.Message}", ex);
            }
        }

        public async Task<byte[]> SignDataAsync(byte[] data, string keyId)
        {
            if (data == null || data.Length == 0)
            {
                throw new ArgumentException("Data cannot be null or empty", nameof(data));
            }

            try
            {
                var key = await GetKeyAsync(keyId);
                using var hmac = new HMACSHA256(key);
                return hmac.ComputeHash(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error signing data with key ID: {KeyId}", keyId);
                throw new SecurityException($"Failed to sign data: {ex.Message}", ex);
            }
        }

        public async Task<bool> VerifySignatureAsync(byte[] data, byte[] signature, string keyId)
        {
            if (data == null || data.Length == 0)
            {
                throw new ArgumentException("Data cannot be null or empty", nameof(data));
            }

            if (signature == null || signature.Length == 0)
            {
                throw new ArgumentException("Signature cannot be null or empty", nameof(signature));
            }

            try
            {
                var computedSignature = await SignDataAsync(data, keyId);
                return CryptographicOperations.FixedTimeEquals(computedSignature, signature);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verifying signature with key ID: {KeyId}", keyId);
                throw new SecurityException($"Failed to verify signature: {ex.Message}", ex);
            }
        }

        public async Task<string> GenerateRandomAsync(int length)
        {
            if (length <= 0)
            {
                throw new ArgumentException("Length must be greater than 0", nameof(length));
            }

            try
            {
                var randomBytes = new byte[length];
                using (var rng = RandomNumberGenerator.Create())
                {
                    rng.GetBytes(randomBytes);
                }
                return Convert.ToBase64String(randomBytes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating random data of length: {Length}", length);
                throw new SecurityException($"Failed to generate random data: {ex.Message}", ex);
            }
        }
    }
} 