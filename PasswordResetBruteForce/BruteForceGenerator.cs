using System.Collections.Generic;

namespace PasswordResetBruteForce
{
    internal class BruteForceGenerator
    {
        private const string Characters =
            "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

        public IEnumerable<string> GeneratePasswords(int length)
        {
            char[] buffer = new char[length];

            foreach (string password in GenerateRecursive(buffer, 0))
            {
                yield return password;
            }
        }

        private IEnumerable<string> GenerateRecursive(
            char[] buffer,
            int position)
        {
            if (position == buffer.Length)
            {
                yield return new string(buffer);
                yield break;
            }

            foreach (char c in Characters)
            {
                buffer[position] = c;

                foreach (string password in GenerateRecursive(
                    buffer,
                    position + 1))
                {
                    yield return password;
                }
            }
        }
    }
}