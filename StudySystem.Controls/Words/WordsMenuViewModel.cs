using System.Collections.Generic;
using Common.UserInterface.Log;
using Common.UserInterface.Menus;
using StudySystem.Controls.Words.Add;
using StudySystem.Controls.Words.Import;
using StudySystem.Controls.Words.List;
using StudySystem.Controls.Model;
using StudySystem.Dictionaries;

namespace StudySystem.Controls.Words
{
    internal class WordsMenuViewModel
    {
        private readonly IWordsCollection wordsCollection;
        private readonly AddWordViewModel newWordViewModel;
        private readonly ImportWordsViewModel importWordsViewModel;

        public WordsMenuViewModel(IWordsCollection wordsCollection, IEnumerable<IWordParser> parsers, ILogger logger)
        {
            this.wordsCollection = wordsCollection;
            newWordViewModel = new AddWordViewModel(this.wordsCollection,
                                                    new WordViewModel(new OrdnetClient(), logger),
                                                    new WordViewModel(new OxfordClient(), logger),
                                                    logger);
            importWordsViewModel = new ImportWordsViewModel(parsers, this.wordsCollection, logger);

            MenuItems = new List<MenuItem>()
            {
                new MenuItem("Add", newWordViewModel),
                new MenuItem("Import", importWordsViewModel),
                new MenuItem("List", new WordListViewModel(this.wordsCollection)),
                new MenuItem("Edit", null),
            };
        }
        public List<MenuItem> MenuItems { get; }
    }
}
