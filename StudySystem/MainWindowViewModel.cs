using System.Collections.Generic;
using Common.UserInterface.Menus;

namespace StudySystem
{
    internal class MainWindowViewModel
    {
        private Words.MenuViewModel wordsMenuViewModel = new Words.MenuViewModel();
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
