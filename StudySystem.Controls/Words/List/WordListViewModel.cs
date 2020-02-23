using System;
using System.Collections.Generic;
using System.Linq;
using StudySystem.Controls.Model;

namespace StudySystem.Controls.Words.List
{
    internal class WordListViewModel
    {
        private readonly IWordsCollection wordsCollection;

        public WordListViewModel(IWordsCollection wordsCollection)
        {
            this.wordsCollection = wordsCollection;
        }

        public IEnumerable<WordListItemViewModel> Words => wordsCollection.Words.Select(w => new WordListItemViewModel(w, SelectEditMenu));
        public Action? SelectEditMenu { get; set; }
    }
}
