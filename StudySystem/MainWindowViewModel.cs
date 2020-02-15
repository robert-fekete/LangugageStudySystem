using System.Collections.Generic;
using Common.UserInterface.Log;
using Common.UserInterface.Menus;

namespace StudySystem
{
    internal class MainWindowViewModel
    {
        private readonly Words.WordsMenuViewModel wordsMenuViewModel;

        private readonly Logger logger = new Logger(@".\Application.log");

        public MainWindowViewModel()
        {
            wordsMenuViewModel = new Words.WordsMenuViewModel(logger);
            MenuItems = new List<MenuItem>()
            {
                new MenuItem("Words", wordsMenuViewModel, true),
                new MenuItem("Log messages", logger),
            };
        }
        public List<MenuItem> MenuItems { get; }
    }
}
