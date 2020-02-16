using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Common.UserInterface.Log;
using Common.UserInterface.Utils;
using StudySystem.Controls.Model;

namespace StudySystem.Controls.Words.Add
{
    internal class AddWordViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private readonly IWordsCollection wordCollection;
        private readonly ILogger logger;

        private string selectedType = string.Empty;
        private IReadOnlyCollection<string> typesIntersect = new string[0];

        public AddWordViewModel(
            IWordsCollection wordCollection,
            IDanishTypeProvider danishProvider,
            IEnglishTypeProvider englishProvider,
            IPhoneticsProvider phoneticsProvider,
            ILogger logger)
        {
            this.wordCollection = wordCollection;
            DanishWord = new WordViewModel(danishProvider, logger);
            EnglishWord = new WordViewModel(englishProvider, logger);
            DanishPhonetics = new PhoneticsViewModel(phoneticsProvider, logger);
            this.logger = logger;

            SaveCommand = new CustomCommand(SaveWordsAsync, CanSaveWords, logger);

            DanishWord.PropertyChanged += RefreshTypeIntersect;
            DanishWord.PropertyChanged += LoadDanishPhonetics;
            EnglishWord.PropertyChanged += RefreshTypeIntersect;
        }

        public ICommand SaveCommand { get; }
        public WordViewModel DanishWord { get; }
        public WordViewModel EnglishWord { get; }
        public PhoneticsViewModel DanishPhonetics { get; }

        public string SelectedType
        {
            get => selectedType;
            set
            {
                selectedType = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedType)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SaveCommand)));
            }
        }

        public IReadOnlyCollection<string> TypesIntersect
        {
            get => typesIntersect;
            set
            {
                typesIntersect = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(TypesIntersect)));
            }
        }

        private void RefreshTypeIntersect(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(WordViewModel.Types))
            {
                TypesIntersect = DanishWord.Types.Intersect(EnglishWord.Types).ToArray();
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SaveCommand)));
            }
        }

        private async void LoadDanishPhonetics(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(WordViewModel.Expression))
            {
                await DanishPhonetics.LoadPhoneticsAsync(DanishWord.Expression);
            }
        }

        private bool CanSaveWords(object obj)
        {
            return DanishWord.IsValid 
                && EnglishWord.IsValid 
                && SelectedType != string.Empty
                && DanishPhonetics.IsValid;
        }

        private async Task SaveWordsAsync(object? _ = null)
        {
            try
            {
                await wordCollection.AddWordAsync(DanishWord.Expression, DanishPhonetics.Phonetics, EnglishWord.Expression, SelectedType);
                await logger.LogInfoAsync($"New translation is added '{DanishWord.Expression}' [{DanishPhonetics.Phonetics}]: '{EnglishWord.Expression}' ({SelectedType})");

                DanishWord.Reset();
                EnglishWord.Reset();
            }
            catch(Exception ex)
            {
                await logger.LogErrorAsync("Error while saving translation.", ex);
            }
        }
    }
}
