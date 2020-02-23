using System;
using System.Threading.Tasks;
using System.Windows.Input;
using Common.UserInterface.Utils;
using StudySystem.Primitives;

namespace StudySystem.Controls.Words.List
{
    internal class WordListItemViewModel
    {
        private readonly Action? selectEditMenu;

        public WordListItemViewModel(Word word, Action? selectEditMenu)
        {
            Word = word;
            this.selectEditMenu = selectEditMenu;
            EditCommand = new CustomCommand(_ =>
            {
                selectEditMenu?.Invoke();
                return Task.CompletedTask;
            }, null);
        }

        public Word Word { get; }
        public ICommand EditCommand { get; }
    }
}
