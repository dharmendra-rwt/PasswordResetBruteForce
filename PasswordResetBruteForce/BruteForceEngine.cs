using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;

namespace PasswordResetBruteForce
{
    internal class BruteForceEngine
    {
        private readonly BruteForceGenerator generator =
            new BruteForceGenerator();

        private readonly PasswordValidator validator =
            new PasswordValidator();

        private CancellationTokenSource? cancellationTokenSource;

        public void Stop()
        {
            cancellationTokenSource?.Cancel();
        }

        public string? FindPassword(string targetHash)
        {
            for (int length = 1; length <= 6; length++)
            {
                foreach (string candidate in generator.GeneratePasswords(length))
                {
                    if (validator.ValidatePassword(
                        candidate,
                        targetHash))
                    {
                        return candidate;
                    }
                }
            }

            return null;
        }

        public string? FindPasswordMultiThread(
            string targetHash)
        {
            cancellationTokenSource =
                new CancellationTokenSource();

            string? foundPassword = null;

            int workerCount =
                Math.Max(
                    1,
                    Environment.ProcessorCount - 1);

            ParallelOptions options =
                new ParallelOptions
                {
                    MaxDegreeOfParallelism =
                        workerCount,

                    CancellationToken =
                        cancellationTokenSource.Token
                };

            try
            {
                for (int length = 1; length <= 6; length++)
                {
                    ConcurrentBag<string> passwords =
                        new ConcurrentBag<string>(
                            generator.GeneratePasswords(length));

                    Parallel.ForEach(
                        passwords,
                        options,
                        (candidate, state) =>
                        {
                            if (validator.ValidatePassword(
                                candidate,
                                targetHash))
                            {
                                foundPassword =
                                    candidate;

                                cancellationTokenSource.Cancel();

                                state.Stop();
                            }
                        });

                    if (foundPassword != null)
                    {
                        return foundPassword;
                    }
                }
            }
            catch (OperationCanceledException)
            {
            }

            return foundPassword;
        }
    }
}