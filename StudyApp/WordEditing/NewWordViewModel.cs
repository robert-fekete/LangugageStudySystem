using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using StudySystem;

namespace StudyApp.WordEditing
{
    internal class NewWordViewModel : INotifyPropertyChanged
    {
        private readonly WordTypeLoader danishLoader = new WordTypeLoader(new OrdnetClient());
        private readonly WordTypeLoader englishLoader = new WordTypeLoader(new OxfordClient());

        private string danishWord;
        private string englishWord;
        
        public NewWordViewModel()
        {
            PropertyChanged += PropertyChangedHandler;
            danishLoader.PropertyChanged += TypesLoaded;
            englishLoader.PropertyChanged += TypesLoaded;
        }

        public string DanishWord
        {
            get => danishWord;
            set
            {
                if (value != danishWord)
                {
                    danishWord = value;
                    OnPropertyChanged();
                }
            }
        }

        internal void SaveTranslation(string danishWord, string englishWord)
        {
            Debug.WriteLine($"{danishWord} - {englishWord}");
            DanishWord = string.Empty;
            EnglishWord = string.Empty;
        }

        public string EnglishWord
        {
            get => englishWord;
            set
            {
                if (value != englishWord)
                {
                    englishWord = value;
                    OnPropertyChanged();
                }
            }
        }

        public WordTypeLoader DanishLoader => danishLoader;
        public WordTypeLoader EnglishLoader => englishLoader;

        public bool IsCommentVisible { get; private set; } = false;
        public bool IsTypeVisible => WordTypes?.Count() > 0;
        public bool IsTypeEnabled => WordTypes?.Count() > 1;
        public IEnumerable<string> WordTypes { get; private set; }


        private void TypesLoaded(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "Types")
            {
                Debug.WriteLine("Word loaded");
                var danishTypes = danishLoader.Types;
                var englishTypes = englishLoader.Types;
                if (danishTypes == null || englishTypes == null)
                {
                    return;
                }
                Debug.WriteLine("Intersect found");

                var intersect = danishTypes.Intersect(englishTypes);
                WordTypes = intersect.Select(t => t.DisplayName);
                OnPropertyChanged(nameof(WordTypes));
                OnPropertyChanged(nameof(IsTypeVisible));
                OnPropertyChanged(nameof(IsTypeEnabled));
            }
        }

        private async void PropertyChangedHandler(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(DanishWord))
            {
                await danishLoader.Load(DanishWord);
            }

            if (e.PropertyName == nameof(EnglishWord))
            {
                await englishLoader.Load(EnglishWord);
            }
        }

        private void OnPropertyChanged([CallerMemberName] string propertyName="")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
