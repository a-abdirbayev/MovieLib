using System;
using System.Security.Cryptography;

namespace VideoRentLib.Core.Security
{
    public static class PasswordHasher
    {
        public const int Iterations = 1300000;
        private const int SaltSize = 32;
        private const int HashSize = 32;

        public static byte[] GenerateSalt()
        {
            byte[] salt = new byte[SaltSize];

            RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider();
            
            rng.GetBytes(salt);

            return salt;
        }

        public static byte[] HashPassword(
            string password,
            byte[] salt,
            int iterations)
        {
            Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations);

            return pbkdf2.GetBytes(HashSize);
        }

        public static bool VerifyPassword(
            string password,
            byte[] salt,
            byte[] expectedHash,
            int iterations)
        {
            byte[] actualHash = HashPassword(password, salt, iterations);

            if (actualHash.Length != expectedHash.Length)
                return false;

            int difference = 0;

            for (int i = 0; i < actualHash.Length; i++)
            {
                difference |= actualHash[i] ^ expectedHash[i];
            }

            return difference == 0;
        }
    }
}
