using System;
using System.Collections.Generic;
using System.Linq;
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

        public IEnumerable<WordListItemViewModel> Words => wordsCollection.Words.OrderBy(w => w.Id)
                                                                                .Select(w => new WordListItemViewModel(w, SelectEditMenu));
        public Action<Word>? SelectEditMenu { get; set; }
    }
}
