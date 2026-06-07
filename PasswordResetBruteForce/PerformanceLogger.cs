using System.Text;

namespace PasswordResetBruteForce
{
    internal class PerformanceLogger
    {
        private readonly StringBuilder logBuilder =
            new StringBuilder();

        public void AddResult(
            string testName,
            double seconds)
        {
            logBuilder.AppendLine(
                $"{testName}: {seconds:F3} seconds");
        }

        public string GetLog()
        {
            return logBuilder.ToString();
        }

        public void Clear()
        {
            logBuilder.Clear();
        }
    }
}