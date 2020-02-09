using System.Collections.Generic;
using Common.UserInterface.Log;
using Common.UserInterface.Menus;
using StudySystem.Words.Add;
using StudySystem.Words.List;
using StudySystem.Words.Model;

namespace StudySystem.Words
{
    internal class WordsMenuViewModel
    {
        private WordsCollection words = new WordsCollection();
        private NewWordViewModel newWordViewModel;
        public WordsMenuViewModel(ILogger logger)
        {
            newWordViewModel = new NewWordViewModel(words, logger);
            MenuItems = new List<MenuItem>()
            {
                new MenuItem("Add", newWordViewModel),
                new MenuItem("List", new WordListViewModel(words)),
                new MenuItem("Edit", null),
            };
        }
        public List<MenuItem> MenuItems { get; }
    }
}
