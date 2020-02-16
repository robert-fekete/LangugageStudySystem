using System;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using Common.UserInterface.Log;
using StudySystem.Controls.Words.Controls;

namespace StudySystem.Controls.Words.Common
{
    internal class PhoneticsViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private readonly ILogger logger;
        private readonly IPhoneticsProvider phoneticsProvider;
        private CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();

        private string phonetics = string.Empty;
        private ResultIndicator resultIndicator = ResultIndicator.None;
        private Task<string> typeLoading = Task.FromResult<string>(string.Empty);

        public PhoneticsViewModel(IPhoneticsProvider phoneticsProvider, ILogger logger)
        {
            this.phoneticsProvider = phoneticsProvider;
            this.logger = logger;
        }

        public string Phonetics
        {
            get => phonetics;
            set
            {
                if (phonetics != value)
                {
                    phonetics = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Phonetics)));
                }
            }
        }

        public ResultIndicator Indicator
        {
            get => resultIndicator;
            set
            {
                resultIndicator = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Indicator)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsValid)));
            }
        }

        public bool IsValid => Indicator == ResultIndicator.Success
                                    && typeLoading.IsCompleted;

        public void Reset()
        {
            Phonetics = string.Empty;
            Indicator = ResultIndicator.None;
            typeLoading = Task.FromResult(string.Empty);
        }

        public async Task LoadPhoneticsAsync(string word)
        {
            StopPreviousRequest();
            if (word == string.Empty)
            {
                HandleEmptyWord();
            }
            else
            {
                await HandleValidWordAsync(word, cancellationTokenSource.Token);
            }
        }

        private void HandleEmptyWord()
        {
            Indicator = ResultIndicator.None;
            Phonetics = string.Empty;
        }

        private async Task HandleValidWordAsync(string word, CancellationToken cancellationToken)
        {
            try
            {
                Indicator = ResultIndicator.Warning;
                typeLoading = Task.Run(async () => await phoneticsProvider.LoadPhoneticsAsync(word, cancellationToken));
                Phonetics = await typeLoading;
                Indicator = ResultIndicator.Success;
                await logger.LogDebugAsync($"Phonetics '{Phonetics}' for '{word}' is loaded");
            }
            catch (OperationCanceledException)
            {
                // Nothing
            }
            catch (Exception ex)
            {
                if (!cancellationToken.IsCancellationRequested)
                {
                    Indicator = ResultIndicator.Error;
                    await logger.LogWarningAsync("Error while loading word type", ex);
                }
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
