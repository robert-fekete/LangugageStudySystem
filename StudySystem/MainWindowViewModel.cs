using System.Collections.Generic;
using Common.UserInterface.Menus;

namespace StudySystem
{
    internal class MainWindowViewModel
    {
        private WordEditing.MenuViewModel wordEditingMenuViewModel = new WordEditing.MenuViewModel();
        public MainWindowViewModel()
        {
            MenuItems = new List<MenuItem>()
            {
                new MenuItem("Words", wordEditingMenuViewModel, true)
            };
        }
        public List<MenuItem> MenuItems { get; }
    }
}
