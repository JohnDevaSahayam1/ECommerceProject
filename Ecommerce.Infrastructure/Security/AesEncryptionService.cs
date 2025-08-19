using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ecommerce.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;

namespace Ecommerce.Infrastructure.Security
{
    public class AesEncryptionService : IEncryptionService
    {
        private readonly byte[] _key; // 32 bytes for AES-256
        private readonly byte[] _iv;  // 16 bytes

        public AesEncryptionService(IConfiguration config)
        {
            // From appsettings: Security:AesKey (Base64), Security:AesIV (Base64)
            _key = Convert.FromBase64String(config["Security:AesKey"]!);
            _iv = Convert.FromBase64String(config["Security:AesIV"]!);
        }

        public string Encrypt(string plainText)
        {
            using var aes = Aes.Create();
            aes.Key = _key; aes.IV = _iv;
            using var enc = aes.CreateEncryptor();
            var bytes = Encoding.UTF8.GetBytes(plainText);
            var cipher = enc.TransformFinalBlock(bytes, 0, bytes.Length);
            return Convert.ToBase64String(cipher);
        }

        public string Decrypt(string cipherText)
        {
            using var aes = Aes.Create();
            aes.Key = _key; aes.IV = _iv;
            using var dec = aes.CreateDecryptor();
            var bytes = Convert.FromBase64String(cipherText);
            var plain = dec.TransformFinalBlock(bytes, 0, bytes.Length);
            return Encoding.UTF8.GetString(plain);
        }
    }
}
