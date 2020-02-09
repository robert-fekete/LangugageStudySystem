using System.Collections.ObjectModel;
using StudySystem.Words.Model;

namespace StudySystem.Words.List
{
    internal class WordListViewModel
    {
        private readonly WordsCollection wordsCollection;

        public WordListViewModel(WordsCollection wordsCollection)
        {
            this.wordsCollection = wordsCollection;
        }

        public ObservableCollection<Word> Words => wordsCollection.Words;
    }
}
