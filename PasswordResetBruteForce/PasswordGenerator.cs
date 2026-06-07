namespace PasswordResetBruteForce
{
    internal class PasswordGenerator
    {
        private static readonly string Characters =
            "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

        private readonly Random random = new Random();

        public string GeneratePassword()
        {
            int length = random.Next(4, 6);

            char[] password = new char[length];

            for (int i = 0; i < length; i++)
            {
                password[i] = Characters[random.Next(Characters.Length)];
            }

            return new string(password);
        }
    }
}