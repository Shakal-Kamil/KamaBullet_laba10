using Konscious.Security.Cryptography;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Laba10Iou
{
    public static class PasswordHelper
    {
        public static string HashPassword(string password)
        {
            var salt = RandomNumberGenerator.GetBytes(16);

            using var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password))
            {
                Salt = salt,
                DegreeOfParallelism = 1,
                Iterations = 3,
                MemorySize = 65536 // 64 МБ
            };

            var hash = argon2.GetBytes(32);
            var combined = new byte[salt.Length + hash.Length];
            Buffer.BlockCopy(salt, 0, combined, 0, salt.Length);
            Buffer.BlockCopy(hash, 0, combined, salt.Length, hash.Length);

            return Convert.ToBase64String(combined);
        }

        public static bool VerifyPassword(string password, string storedHash)
        {
            var combined = Convert.FromBase64String(storedHash);
            if (combined.Length < 48) return false;

            var salt = combined.Take(16).ToArray();
            var originalHash = combined.Skip(16).Take(32).ToArray();

            using var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password))
            {
                Salt = salt,
                DegreeOfParallelism = 1,
                Iterations = 3,
                MemorySize = 65536
            };

            var newHash = argon2.GetBytes(32);
            return CryptographicOperations.FixedTimeEquals(originalHash, newHash);
        }
    }
}
