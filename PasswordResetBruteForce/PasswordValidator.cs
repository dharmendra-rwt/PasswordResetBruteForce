namespace PasswordResetBruteForce
{
    internal class PasswordValidator
    {
        private readonly PasswordHasher passwordHasher =
            new PasswordHasher();

        public bool ValidatePassword(
            string password,
            string targetHash)
        {
            string generatedHash =
                passwordHasher.HashPassword(password);

            return generatedHash == targetHash;
        }
    }
}