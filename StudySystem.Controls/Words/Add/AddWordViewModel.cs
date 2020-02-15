using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Common.UserInterface.Log;
using Common.UserInterface.Utils;
using StudySystem.Controls.Model;
using StudySystem.Dictionaries;

namespace StudySystem.Controls.Words.Add
{
    internal class AddWordViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private readonly IWordsCollection wordCollection;
        private readonly ILogger logger;

        private string selectedType = string.Empty;
        private IReadOnlyCollection<string> typesIntersect = new string[0];

        public AddWordViewModel(IWordsCollection wordCollection, OrdnetClient danishProvider, OxfordClient englishProvider, ILogger logger)
        {
            this.wordCollection = wordCollection;
            DanishWord = new WordViewModel(danishProvider, logger);
            EnglishWord = new WordViewModel(englishProvider, logger);
            this.logger = logger;

            SaveCommand = new CustomCommand(SaveWordsAsync, CanSaveWords, logger);

            DanishWord.PropertyChanged += RefreshTypeIntersect;
            EnglishWord.PropertyChanged += RefreshTypeIntersect;
        }

        public ICommand SaveCommand { get; }
        public WordViewModel DanishWord { get; }
        public WordViewModel EnglishWord { get; }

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
                
        private bool CanSaveWords(object obj)
        {
            //logger.LogDebugAsync($"IsReadyToSubmit: IsValid: {builder.IsValid}, Danish not loading: {!danishLoader.IsLoading}, English not loading: { !englishLoader.IsLoading}");
            return DanishWord.IsValid && EnglishWord.IsValid && SelectedType != string.Empty;
        }

        private async Task SaveWordsAsync(object? _ = null)
        {
            try
            {
                await wordCollection.AddWordAsync(DanishWord.Expression, EnglishWord.Expression, SelectedType);
                await logger.LogInfoAsync($"New translation is added [{DanishWord.Expression} - {EnglishWord.Expression} ({SelectedType})]");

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
