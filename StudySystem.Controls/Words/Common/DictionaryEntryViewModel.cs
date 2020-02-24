using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Common.UserInterface.Log;
using StudySystem.Controls.Model;
using StudySystem.Primitives;

namespace StudySystem.Controls.Words.Common
{
    // TODO: BUG!! Combobox doesn't pick first item sometimes. Repro: Type "mand" and "little". Removing 'd' from mand(=man) and adding it again will trigger the bug
    internal class DictionaryEntryViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private readonly ILogger logger;
        private CancellationTokenSource danishCancellationTokenSource = new CancellationTokenSource();
        private CancellationTokenSource englishCancellationTokenSource = new CancellationTokenSource();

        private string selectedType = string.Empty;
        private IReadOnlyCollection<string> typesIntersect = new string[0];

        public DictionaryEntryViewModel(IDanishTypeProvider danishProvider,
                                        IEnglishTypeProvider englishProvider,
                                        IPhoneticsProvider phoneticsProvider,
                                        ILogger logger)
        {
            DanishWord = new WordViewModel(danishProvider, logger);
            EnglishWord = new WordViewModel(englishProvider, logger);
            DanishPhonetics = new PhoneticsViewModel(phoneticsProvider, logger);

            DanishWord.PropertyChanged += DanishExpressionChanged;
            EnglishWord.PropertyChanged += EnglishExpressionChanged;
            DanishWord.PropertyChanged += RefreshTypeIntersect;
            EnglishWord.PropertyChanged += RefreshTypeIntersect;
            this.logger = logger;

            //DanishWord.PropertyChanged += UpdateIsReady;
            //EnglishWord.PropertyChanged += UpdateIsReady;
            //DanishPhonetics.PropertyChanged += UpdateIsReady;
        }

        public bool IsInteractive { get; set; } = false;
        public WordViewModel DanishWord { get; }
        public WordViewModel EnglishWord { get; }
        public PhoneticsViewModel DanishPhonetics { get; }
        public bool IsReady => DanishWord.IsValid 
                               && EnglishWord.IsValid 
                               && SelectedType != string.Empty
                               && DanishPhonetics.IsValid;
        
        public string? SelectedType
        {
            get => selectedType;
            set
            {
                if (value != null)
                {
                    selectedType = value;
                }
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedType)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsReady)));
            }
        }

        public IReadOnlyCollection<string> TypesIntersect
        {
            get => typesIntersect;
            set
            {
                typesIntersect = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(TypesIntersect)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsReady)));
            }
        }

        public async Task LoadInfoAsync(CancellationToken cancellationToken)
        {
            await DanishWord.LoadTypeAsync(!IsInteractive, cancellationToken);
            await DanishPhonetics.LoadPhoneticsAsync(DanishWord.Expression, !IsInteractive, cancellationToken);
            await EnglishWord.LoadTypeAsync(!IsInteractive, cancellationToken);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsReady)));
        }

        public async Task SaveWordAsync(IWordsCollection wordCollection, CancellationToken cancellationToken)
        {
            await wordCollection.AddWordAsync(DanishWord.Expression, DanishPhonetics.Phonetics, EnglishWord.Expression, selectedType, cancellationToken);
        }

        public void Reset()
        {
            DanishWord.Reset();
            EnglishWord.Reset();
        }

        private void RefreshTypeIntersect(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(WordViewModel.Types))
            {
                var intersect = DanishWord.Types.Intersect(EnglishWord.Types).ToArray();
                if (intersect.Any())
                {
                    TypesIntersect = intersect;
                }
                else
                {
                    TypesIntersect = DanishWord.Types;
                }
                SelectedType = TypesIntersect.FirstOrDefault();
            }
        }

        private async void DanishExpressionChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(WordViewModel.Expression) && IsInteractive)
            {
                danishCancellationTokenSource.Cancel();
                danishCancellationTokenSource.Dispose();
                danishCancellationTokenSource = new CancellationTokenSource();
                await Task.Run(async () => await LoadDanishInfo(danishCancellationTokenSource.Token));
            }
        }

        private async Task LoadDanishInfo(CancellationToken cancellationToken)
        {
            await DanishWord.LoadTypeAsync(!IsInteractive, cancellationToken);
            await DanishPhonetics.LoadPhoneticsAsync(DanishWord.Expression, !IsInteractive, cancellationToken);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsReady)));
        }

        private async void EnglishExpressionChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(WordViewModel.Expression) && IsInteractive)
            {
                englishCancellationTokenSource.Cancel();
                englishCancellationTokenSource.Dispose();
                englishCancellationTokenSource = new CancellationTokenSource();
                await Task.Run(async () => await LoadEnglishInfo(englishCancellationTokenSource.Token));
            }
        }

        private async Task LoadEnglishInfo(CancellationToken cancellationToken)
        {
            await EnglishWord.LoadTypeAsync(!IsInteractive, cancellationToken);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsReady)));
        }

        //private void UpdateIsReady(object sender, PropertyChangedEventArgs e)
        //{
        //    if (e.PropertyName == nameof(WordViewModel.IsValid))
        //    {
        //    }
        //}
    }
}
