using System;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using StudySystem.Controls.Words.Controls;
using StudySystem.Dictionaries;
using Common.UserInterface.Log;

namespace StudySystem.Controls.Words
{
    internal class TypeLoader
    {
        private readonly string PHRASE_TEXT = "Phrase";
        private readonly IDictionaryClient client;
        private readonly Action<ResultIndicator> errorHandler;
        private readonly Action<string[]> resultHandler;
        private readonly ILogger logger;
        private readonly AsyncAutoResetEvent isIdle = new AsyncAutoResetEvent(true);

        private CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();

        public TypeLoader(IDictionaryClient client, Action<ResultIndicator> errorHandler, Action<string[]> resultHandler, ILogger logger)
        {
            this.client = client;
            this.errorHandler = errorHandler;
            this.resultHandler = resultHandler;
            this.logger = logger;
        }

        public bool IsLoading { get; internal set; }
        
        internal async Task RefreshAsync(string word)
        {
            StopPreviousRequest();
            errorHandler(ResultIndicator.None);

            if (string.IsNullOrEmpty(word))
            {
                errorHandler(ResultIndicator.Success);
                resultHandler(new string[0]);
                return;
            }

            if (word.Contains(' '))
            {
                errorHandler(ResultIndicator.Success);
                resultHandler(new[] { PHRASE_TEXT });
                return;
            }

            await GetTypesAync(word);
        }

        private async Task GetTypesAync(string word)
        {
            var cancellationToken = cancellationTokenSource.Token;
            try
            {
                await isIdle.WaitAsync();
                IsLoading = true;

                var newTypes = await client.GetWordTypesAsync(word, cancellationToken);

                if (newTypes == null)
                {
                    await logger.LogDebugAsync($"Getting type for: {word}. Returned types is null");
                    errorHandler(ResultIndicator.Warning);
                    resultHandler(new string[0]);
                    return;
                }

                var result = newTypes.Select(t => t.DisplayName).ToArray();

                resultHandler(result);
                if (result.Length == 0)
                {
                    errorHandler(ResultIndicator.Warning);
                }
                else
                {
                    errorHandler(ResultIndicator.Success);
                }
            }
            catch (TaskCanceledException)
            {
                await logger.LogDebugAsync("Type fetching task was cancelled");
            }
            catch (InvalidOperationException ex)
            {
                // e.g. If the CSS selector is not correct
                errorHandler(ResultIndicator.Warning);
                await logger.LogDebugAsync($"Error while loading {word}: {ex.Message}");
            }
            catch (Exception ex)
            {
                errorHandler(ResultIndicator.Error);
                await logger.LogDebugAsync($"Unexpected error: {ex.Message}.");
                throw;
            }
            finally
            {
                IsLoading = false;
                isIdle.Set();
            }
        }

        private void StopPreviousRequest()
        {
            cancellationTokenSource.Cancel();
            cancellationTokenSource.Dispose();
            cancellationTokenSource = new CancellationTokenSource();
        }
    }
}
