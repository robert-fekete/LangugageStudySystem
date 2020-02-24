using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Common.UserInterface.Menus;
using StudySystem.Controls.Words.Add;
using StudySystem.Controls.Words.Edit;
using StudySystem.Controls.Words.Import;
using StudySystem.Controls.Words.List;
using StudySystem.Primitives;

namespace StudySystem.Controls.Words
{
    internal class WordsMenuViewModel : INotifyPropertyChanged
    {
        private static readonly string AddMenuLabel = "Add";
        private static readonly string ImportMenuLabel = "Import";
        private static readonly string ListMenuLabel = "List";
        private static readonly string EditMenuLabel = "Edit";

        public event PropertyChangedEventHandler? PropertyChanged;
        private readonly EditWordViewModel editWordViewModel;

        public WordsMenuViewModel(AddWordViewModel addWordViewModel,
                                  ImportWordsViewModel importWordsViewModel,
                                  WordListViewModel wordListViewModel,
                                  EditWordViewModel editWordViewModel)
        {
            wordListViewModel.SelectEditMenu = EditWord;
            editWordViewModel.SelectListMenu = () => SelectMenu(ListMenuLabel);

            MenuItems = new List<MenuItem>()
            {
                new MenuItem(AddMenuLabel, addWordViewModel),
                new MenuItem(ImportMenuLabel, importWordsViewModel),
                new MenuItem(ListMenuLabel, wordListViewModel),
                new MenuItem(EditMenuLabel, editWordViewModel),
            };

            this.editWordViewModel = editWordViewModel;
            SelectedMenu = FindMenu(ListMenuLabel);
        }

        public List<MenuItem> MenuItems { get; }
        public MenuItem SelectedMenu { get; set; }

        public void SelectMenu(string menuLabel)
        {
            SelectedMenu = FindMenu(menuLabel);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedMenu)));
        }

        // Had to split SelectMenu and FindMenu in two, so 'SelectedMenu' is explicitly
        // set in the constructor. Otherwise compiler complains about 'SelectedMenu' is
        // null even if it's set in SelectMenu
        private MenuItem FindMenu(string menuLabel)
        {
            return MenuItems.First(mi => mi.DisplayName == menuLabel);
        }

        private void EditWord(Word word)
        {
            editWordViewModel.SetWord(word);
            SelectMenu(EditMenuLabel);
        }
    }
}
