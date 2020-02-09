using System;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Common.UserInterface.Log;
using StudySystem.Dictionaries;
using StudySystem.Words.Controls;
using StudySystem.Words.Model;

namespace StudySystem.Words.Add
{
    internal class NewWordViewModel : INotifyPropertyChanged
    {
        private readonly EntryBuilder builder = new EntryBuilder();
        private readonly TypeLoader danishLoader;
        private readonly TypeLoader englishLoader;
        private readonly WordsCollection wordCollection;
        private readonly ILogger logger;
        private ResultIndicator danishIndicator = ResultIndicator.None;
        private ResultIndicator englishIndicator = ResultIndicator.None;

        private string[] danishTypes = new string[0];
        private string[] englishTypes = new string[0];
        private string[] typesIntersect;

        public NewWordViewModel(WordsCollection wordCollection, ILogger logger)
        {
            danishLoader = new TypeLoader(new OrdnetClient(),
                                     indicator => DanishIndicator = indicator,
                                     result =>
                                     {
                                         DanishTypes = result;
                                     },
                                     logger);
            englishLoader = new TypeLoader(new OxfordClient(),
                                      indicator => EnglishIndicator = indicator,
                                      result =>
                                      {
                                          EnglishTypes = result;
                                      },
                                      logger);
            this.wordCollection = wordCollection;
            this.logger = logger;
        }

        public string DanishTerm
        {
            get => builder.Danish;
            set
            {
                if (builder.Danish != value)
                {
                    builder.Danish = value;
                    RefreshDanish();
                }
            }
        }

        public string EnglishTerm
        {
            get => builder.English;
            set
            {
                if (builder.English != value)
                {
                    builder.English = value;
                    RefreshEnglish();
                }
            }
        }
        public string Type
        {
            get => builder.Type;
            set
            {
                logger.LogDebugAsync($"New type selected '{value}'");
                builder.Type = value;
            }
        }

        public string[] DanishTypes
        {
            get => danishTypes;
            set
            {
                danishTypes = value;
                RefreshIntersect();
                OnPropertyChanged();
            }
        }

        public string[] EnglishTypes
        {
            get => englishTypes;
            set
            {
                englishTypes = value;
                RefreshIntersect();
            }
        }

        public string[] TypesIntersect
        {
            get => typesIntersect;
            set
            {
                typesIntersect = value;
                OnPropertyChanged();
            }
        }

        public bool IsReadyToSubmit {
            get
            {
                logger.LogDebugAsync($"IsReadyToSubmit: IsValid: {builder.IsValid}, Danish not loading: {!danishLoader.IsLoading}, English not loading: { !englishLoader.IsLoading}");
                return builder.IsValid && !danishLoader.IsLoading && !englishLoader.IsLoading;
            }
        }

        public bool IsCommentVisible { get; private set; } = false;
        
        public ResultIndicator DanishIndicator
        {
            get => danishIndicator;
            set
            {
                danishIndicator = value;
                OnPropertyChanged();
            }
        }

        public ResultIndicator EnglishIndicator
        {
            get => englishIndicator;
            set
            {
                englishIndicator = value;
                OnPropertyChanged();
            }
        }

        private async void RefreshDanish()
        {
            try
            {
                await danishLoader.RefreshAsync(builder.Danish);
                OnPropertyChanged(nameof(IsReadyToSubmit));
            }
            catch(Exception ex)
            {
                await logger.LogWarningAsync("Error while loading danish type", ex);
            }
        }

        private async void RefreshEnglish()
        {
            try
            {
                await englishLoader.RefreshAsync(builder.English);
                OnPropertyChanged(nameof(IsReadyToSubmit));
            }
            catch(Exception ex)
            {
                await logger.LogWarningAsync("Error while loading english type", ex);
            }
        }

        private void RefreshIntersect()
        {
            TypesIntersect = danishTypes.Intersect(englishTypes).ToArray();
        }

        private void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public event PropertyChangedEventHandler PropertyChanged;
        
        internal async Task SaveTranslationAsync(string danishWord, string englishWord)
        {
            try
            {
                await wordCollection.AddWordAsync(builder.Danish, builder.English, builder.Type);
                await logger.LogInfoAsync($"New translation is added [{builder.Danish} - {builder.English} ({builder.Type})]");
                DanishTerm = string.Empty;
                EnglishTerm = string.Empty;
                Type = null;
                OnPropertyChanged(nameof(Type));
                OnPropertyChanged(nameof(DanishTerm));
                OnPropertyChanged(nameof(EnglishTerm));
            }
            catch(Exception ex)
            {
                await logger.LogErrorAsync("Error while saving translation.", ex);
            }
        }
    }
}
