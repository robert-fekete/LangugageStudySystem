using System.Collections.Generic;
using Common.UserInterface.Menus;

namespace StudySystem.Words
{
    internal class MenuViewModel
    {
        private NewWordViewModel newWordViewModel = new NewWordViewModel();
        public MenuViewModel()
        {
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
