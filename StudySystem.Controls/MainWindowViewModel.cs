using System.Collections.Generic;
using Common.UserInterface.Log;
using Common.UserInterface.Menus;
using StudySystem.Controls.Words;

namespace StudySystem.Controls
{
    internal class MainWindowViewModel
    {
        public MainWindowViewModel(WordsMenuViewModel wordsMenuViewModel, Logger logger)
        {
            MenuItems = new List<MenuItem>()
            {
                new MenuItem("Words", wordsMenuViewModel, true),
                new MenuItem("Log messages", logger),
            };
        }
        public List<MenuItem> MenuItems { get; }
    }
}
