using System.Collections.ObjectModel;
using StudySystem.Controls.Model;
using StudySystem.Primitives;

namespace StudySystem.Controls.Words.List
{
    internal class WordListViewModel
    {
        private readonly IWordsCollection wordsCollection;

        public WordListViewModel(IWordsCollection wordsCollection)
        {
            this.wordsCollection = wordsCollection;
        }

        public ObservableCollection<Word> Words => wordsCollection.Words;
    }
}
