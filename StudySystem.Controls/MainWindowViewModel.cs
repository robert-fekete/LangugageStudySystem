using System.Collections.Generic;
using Common.UserInterface.Log;
using Common.UserInterface.Menus;
using StudySystem.Controls.Model;
using StudySystem.Controls.Words.Import;

namespace StudySystem.Controls
{
    internal class MainWindowViewModel
    {
        private readonly Words.WordsMenuViewModel wordsMenuViewModel;
        private readonly IEnumerable<IWordParser> importParsers = new IWordParser[] { };

        private readonly Logger logger = new Logger(@".\Application.log");

        public MainWindowViewModel(IWordsCollection wordsCollection)
        {
            wordsMenuViewModel = new Words.WordsMenuViewModel(wordsCollection, importParsers, logger);
            MenuItems = new List<MenuItem>()
            {
                new MenuItem("Words", wordsMenuViewModel, true),
                new MenuItem("Log messages", logger),
            };
        }
        public List<MenuItem> MenuItems { get; }
    }
}
