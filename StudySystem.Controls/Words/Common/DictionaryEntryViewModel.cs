using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Common.UserInterface.Log;
using StudySystem.Primitives;

namespace StudySystem.Controls.Words.Common
{
    internal class DictionaryEntryViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        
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

            DanishWord.PropertyChanged += RefreshTypeIntersect;
            DanishWord.PropertyChanged += LoadDanishPhonetics;
            EnglishWord.PropertyChanged += RefreshTypeIntersect;

            DanishWord.PropertyChanged += UpdateIsReady;
            EnglishWord.PropertyChanged += UpdateIsReady;
            DanishPhonetics.PropertyChanged += UpdateIsReady;
        }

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

        public Word CreateWord()
        {
            return new Word(DanishWord.Expression, EnglishWord.Expression, DanishPhonetics.Phonetics, selectedType);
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

        private async void LoadDanishPhonetics(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(WordViewModel.Expression))
            {
                await DanishPhonetics.LoadPhoneticsAsync(DanishWord.Expression);
            }
        }

        private void UpdateIsReady(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(WordViewModel.IsValid))
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsReady)));
            }
        }
    }
}
