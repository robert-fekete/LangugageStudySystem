using System.Collections.Generic;
using Common.UserInterface.Log;
using Common.UserInterface.Menus;
using StudySystem.Words.Add;

namespace StudySystem.Words
{
    internal class WordsMenuViewModel
    {
        private NewWordViewModel newWordViewModel;
        public WordsMenuViewModel(ILogger logger)
        {
            newWordViewModel = new NewWordViewModel(logger);
            MenuItems = new List<MenuItem>()
            {
                new MenuItem("Add", newWordViewModel),
                new MenuItem("List", null),
                new MenuItem("Edit", null),
            };
        }
        public List<MenuItem> MenuItems { get; }
    }
}
