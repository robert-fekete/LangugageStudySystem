using System.Collections.Generic;
using Common.UserInterface.Menus;

namespace StudySystem
{
    internal class MainWindowViewModel
    {
        private Words.WordsMenuViewModel wordsMenuViewModel = new Words.WordsMenuViewModel();
        public MainWindowViewModel()
        {
            MenuItems = new List<MenuItem>()
            {
                new MenuItem("Words", wordsMenuViewModel, true)
            };
        }
        public List<MenuItem> MenuItems { get; }
    }
}
