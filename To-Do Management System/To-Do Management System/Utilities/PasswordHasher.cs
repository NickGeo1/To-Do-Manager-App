using System;
using System.Security.Cryptography;

namespace To_Do_Management_System.Utilities
{
    public static class PasswordHasher
    {
        private const int SaltSize = 16;       // 128 bits
        private const int HashSize = 32;       // 256 bits
        private const int Iterations = 600_000;

        private static byte[] GenerateSalt()
        {
            byte[] salt = new byte[SaltSize];

            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            return salt;
        }

        public static (string hash, string salt) GenerateNewHash(string password)
        {
            byte[] saltBytes = GenerateSalt();

            using (var pbkdf2 = new Rfc2898DeriveBytes(
                password,
                saltBytes,
                Iterations,
                HashAlgorithmName.SHA256))
            {
                byte[] hashBytes = pbkdf2.GetBytes(HashSize);

                return (Convert.ToBase64String(hashBytes), Convert.ToBase64String(saltBytes));
            }
        }

        public static string GenerateHash(string password, string base64Salt)
        {
            byte[] saltBytes = Convert.FromBase64String(base64Salt);

            using (var pbkdf2 = new Rfc2898DeriveBytes(
                password,
                saltBytes,
                Iterations,
                HashAlgorithmName.SHA256))
            {
                byte[] hashBytes = pbkdf2.GetBytes(HashSize);

                return Convert.ToBase64String(hashBytes);
            }
        }

    }
}