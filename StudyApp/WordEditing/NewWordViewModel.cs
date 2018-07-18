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
        private string danishWord;
        private string englishWord;
        
        public NewWordViewModel()
        {
            PropertyChanged += PropertyChangedHandler;
            DanishLoader.PropertyChanged += DanishTypesLoaded;
            EnglishLoader.PropertyChanged += EnglishTypesLoaded;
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
                    OnPropertyChanged(nameof(IsReadyToSubmit));
                }
            }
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
                    OnPropertyChanged(nameof(IsReadyToSubmit));
                }
            }
        }

        public bool IsReadyToSubmit => !string.IsNullOrEmpty(DanishWord) && !string.IsNullOrEmpty(EnglishWord) && DanishLoader.Count > 0 && EnglishLoader.Count > 0;
        public bool IsCommentVisible { get; private set; } = false;
        public bool IsTypeWarningVisible => (WordTypes == null || !WordTypes.Any()) && DanishLoader.Count > 0;
        public string[] WordTypes { get; private set; } = new string[0];

        public WordTypeLoader DanishLoader { get; } = new WordTypeLoader(new OrdnetClient());
        public WordTypeLoader EnglishLoader { get; } = new WordTypeLoader(new OxfordClient());
        
        internal void SaveTranslation(string danishWord, string englishWord)
        {
            Debug.WriteLine($"{danishWord} - {englishWord}");
            DanishWord = string.Empty;
            EnglishWord = string.Empty;
            WordTypes = null;
            OnPropertyChanged(nameof(WordTypes));
        }

        private void DanishTypesLoaded(object sender, PropertyChangedEventArgs e)
        {
            OnPropertyChanged(nameof(IsTypeWarningVisible));
            if (e.PropertyName == nameof(WordTypeLoader.Types))
            {
                RefreshWordTypes();
            }
            if (e.PropertyName == nameof(WordTypeLoader.Count))
            {
                OnPropertyChanged(nameof(IsReadyToSubmit));
            }
        }

        private void EnglishTypesLoaded(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(WordTypeLoader.Types))
            {
                RefreshWordTypes();
            }
            if (e.PropertyName == nameof(WordTypeLoader.Count))
            {
                OnPropertyChanged(nameof(IsReadyToSubmit));
            }
        }

        private void RefreshWordTypes()
        {
            Debug.WriteLine("Word loaded");
            var danishTypes = DanishLoader.Types;
            var englishTypes = EnglishLoader.Types;
            if (danishTypes == null || englishTypes == null || danishTypes.Count() == 0 || englishTypes.Count() == 0)
            {
                WordTypes = new string[0];
            }
            else
            {
                Debug.WriteLine("Intersect found");

                var intersect = danishTypes.Intersect(englishTypes);
                WordTypes = intersect.Select(t => t.DisplayName).ToArray();
            }
            OnPropertyChanged(nameof(WordTypes));
            OnPropertyChanged(nameof(IsTypeWarningVisible));
        }

        private async void PropertyChangedHandler(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(DanishWord))
            {
                await DanishLoader.Load(DanishWord);
            }

            if (e.PropertyName == nameof(EnglishWord))
            {
                await EnglishLoader.Load(EnglishWord);
            }
        }

        private void OnPropertyChanged([CallerMemberName] string propertyName="")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
