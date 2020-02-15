using System.Collections.Generic;
using Common.UserInterface.Log;
using Common.UserInterface.Menus;
using StudySystem.Words.Add;
using StudySystem.Words.Import;
using StudySystem.Words.List;
using StudySystem.Model;

namespace StudySystem.Words
{
    internal class WordsMenuViewModel
    {
        private WordsCollection words = new WordsCollection();
        private AddWordViewModel newWordViewModel;
        private ImportWordsViewModel importWordsViewModel;

        public WordsMenuViewModel(IEnumerable<IWordParser> parsers, ILogger logger)
        {
            newWordViewModel = new AddWordViewModel(words, logger);
            importWordsViewModel = new ImportWordsViewModel(parsers, words, logger);

            MenuItems = new List<MenuItem>()
            {
                new MenuItem("Add", newWordViewModel),
                new MenuItem("Import", importWordsViewModel),
                new MenuItem("List", new WordListViewModel(words)),
                new MenuItem("Edit", null),
            };
        }
        public List<MenuItem> MenuItems { get; }
    }
}
