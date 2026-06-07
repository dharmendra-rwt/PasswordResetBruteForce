using System.Security.Cryptography;
using System.Text;

namespace PasswordResetBruteForce
{
    internal class PasswordHasher
    {
        private const string Salt = "MyStaticSalt123";

        public string HashPassword(string password)
        {
            string saltedPassword = password + Salt;

            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes =
                    sha256.ComputeHash(
                        Encoding.UTF8.GetBytes(saltedPassword));

                StringBuilder builder = new StringBuilder();

                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }

                return builder.ToString();
            }
        }
    }
}