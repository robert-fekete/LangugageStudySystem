using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using Common.UserInterface.Log;
using StudySystem.Controls.Words.Controls;
using StudySystem.Dictionaries;

namespace StudySystem.Controls.Words.Add
{
    internal class WordViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private static readonly string phraseText = "Phrase";
        private readonly ILogger logger;
        private readonly IDictionaryClient typeProvider;
        private CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();

        private string expression = string.Empty;
        private IReadOnlyCollection<string> types = new string[0];
        private ResultIndicator resultIndicator = ResultIndicator.None;
        private Task<IReadOnlyCollection<string>> typeLoading = Task.FromResult<IReadOnlyCollection<string>>(new string[0]);

        public WordViewModel(IDictionaryClient typeProvider, ILogger logger)
        {
            this.typeProvider = typeProvider;
            this.logger = logger;
            PropertyChanged += ExpressionPropertyChanged;
        }

        public string Expression
        {
            get => expression;
            set
            {
                if (expression != value)
                {
                    expression = value;
                    Indicator = ResultIndicator.Warning;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Expression)));
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsValid)));
                }
            }
        }

        public IReadOnlyCollection<string> Types
        {
            get => types;
            set
            {
                if (types != value)
                {
                    types = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Types)));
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

        public bool IsValid => Expression != string.Empty
            && Indicator == ResultIndicator.Success
            && typeLoading.IsCompleted;

        public void Reset()
        {
            Expression = string.Empty;
            Types = new string[0];
            Indicator = ResultIndicator.None;
            typeLoading = Task.FromResult<IReadOnlyCollection<string>>(new string[0]);
        }

        private async void ExpressionPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(Expression))
            {
                StopPreviousRequest();
                if (Expression == string.Empty)
                {
                    HandleEmptyWord();
                }
                else if (Expression.Contains(' '))
                {
                    HandlePhrase();
                }
                else
                {
                    await HandleValidWord(cancellationTokenSource.Token);
                }
            }
        }

        private async Task HandleValidWord(CancellationToken cancellationToken)
        {
            try
            {
                typeLoading = Task.Run(async () => await typeProvider.LoadWordTypesAsync(Expression, cancellationToken));
                Types = await typeLoading;
                Indicator = ResultIndicator.Success;
                await logger.LogDebugAsync($"{Types.Count} types are loaded");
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

        private void HandleEmptyWord()
        {
            Indicator = ResultIndicator.None;
            Types = new string[0];
        }

        private void HandlePhrase()
        {
            Indicator = ResultIndicator.Success;
            Types = new[] { phraseText };
        }

        private void StopPreviousRequest()
        {
            cancellationTokenSource.Cancel();
            cancellationTokenSource.Dispose();
            cancellationTokenSource = new CancellationTokenSource();
        }
    }
}
