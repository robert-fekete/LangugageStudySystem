using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using StudySystem.WordEditing.Controls;
using StudySystem.Dictionaries;

namespace StudySystem.WordEditing
{
    internal class NewWordViewModel : INotifyPropertyChanged
    {
        private readonly EntryBuilder builder = new EntryBuilder();
        private readonly TypeLoader danishLoader;
        private readonly TypeLoader englishLoader;

        private ResultIndicator danishIndicator = ResultIndicator.None;
        private ResultIndicator englishIndicator = ResultIndicator.None;

        private string[] danishTypes = new string[0];
        private string[] englishTypes = new string[0];
        private string[] typesIntersect;

        public NewWordViewModel()
        {
            danishLoader = new TypeLoader(new OrdnetClient(),
                                     indicator => DanishIndicator = indicator,
                                     result =>
                                     {
                                         DanishTypes = result;
                                     });
            englishLoader = new TypeLoader(new OxfordClient(),
                                      indicator => EnglishIndicator = indicator,
                                      result =>
                                      {
                                          EnglishTypes = result;
                                      });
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
                Debug.WriteLine($"New Type {value}");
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
                Debug.WriteLine($"{builder.IsValid},{!danishLoader.IsLoading}, { !englishLoader.IsLoading}");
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
            await danishLoader.RefreshAsync(builder.Danish);
            OnPropertyChanged(nameof(IsReadyToSubmit));
        }

        private async void RefreshEnglish()
        {
            await englishLoader.RefreshAsync(builder.English);
            OnPropertyChanged(nameof(IsReadyToSubmit));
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
        
        internal void SaveTranslation(string danishWord, string englishWord)
        {
            //Debug.WriteLine($"{danishWord} - {englishWord}");
            //DanishWord = string.Empty;
            //EnglishWord = string.Empty;
            //WordTypes = null;
            //OnPropertyChanged(nameof(WordTypes));
        }
    }
}
