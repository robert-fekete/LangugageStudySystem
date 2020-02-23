using System.Collections.Generic;
using Common.UserInterface.Menus;
using StudySystem.Controls.Words.Add;
using StudySystem.Controls.Words.Edit;
using StudySystem.Controls.Words.Import;
using StudySystem.Controls.Words.List;

namespace StudySystem.Controls.Words
{
    internal class WordsMenuViewModel
    {
        public WordsMenuViewModel(AddWordViewModel addWordViewModel,
                                  ImportWordsViewModel importWordsViewModel,
                                  WordListViewModel wordListViewModel,
                                  EditWordViewModel editWordViewModel)
        { 
            MenuItems = new List<MenuItem>()
            {
                new MenuItem("Add", addWordViewModel),
                new MenuItem("Import", importWordsViewModel),
                new MenuItem("List", wordListViewModel),
                new MenuItem("Edit", editWordViewModel),
            };
        }

        public List<MenuItem> MenuItems { get; }
    }
}
