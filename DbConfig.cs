using System;
using System.Configuration;
using System.Security.Cryptography;
using System.Text;

namespace ProductManagerApp
{
    public static class DbConfig
    {
        public static string ConnStr
        {
            get
            {
                return ConfigurationManager.ConnectionStrings["ProductDb"].ConnectionString;
            }
        }

        public static string HashPassword(string password)
        {
            byte[] saltBytes = new byte[16];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(saltBytes);
            }

            string salt = Convert.ToBase64String(saltBytes);
            string hash = ComputeSha256(salt + password);
            return salt + ":" + hash;
        }

        public static bool VerifyPassword(string password, string storedHash)
        {
            if (string.IsNullOrEmpty(storedHash) || !storedHash.Contains(":"))
                return false;

            string[] parts = storedHash.Split(':');
            if (parts.Length != 2)
                return false;

            string salt = parts[0];
            string expectedHash = parts[1];
            string actualHash = ComputeSha256(salt + password);

            return actualHash == expectedHash;
        }

        private static string ComputeSha256(string input)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(input);
                byte[] digest = sha.ComputeHash(bytes);
                return Convert.ToBase64String(digest);
            }
        }
    }
}
