using System.Security.Cryptography;

namespace TaskManagementSystem
{
    // PBKDF2-SHA256 with a random salt for every user
    public static class PasswordHelper
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 600000;

        public static byte[] GenerateSalt()
        {
            byte[] salt = new byte[SaltSize];

            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            return salt;
        }

        public static byte[] HashPassword(string password, byte[] salt)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(
                password, salt, Iterations, HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(HashSize);
            }
        }

        public static bool VerifyPassword(
            string password, byte[] salt, byte[] storedHash)
        {
            byte[] newHash = HashPassword(password, salt);

            if (newHash.Length != storedHash.Length)
                return false;

            // Compare every byte so the time taken does not reveal the match
            int difference = 0;

            for (int i = 0; i < newHash.Length; i++)
            {
                difference |= newHash[i] ^ storedHash[i];
            }

            return difference == 0;
        }
    }
}
