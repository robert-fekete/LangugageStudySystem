using System;
using System.Threading.Tasks;
using System.Windows.Input;
using Common.UserInterface.Utils;
using StudySystem.Primitives;

namespace StudySystem.Controls.Words.List
{
    internal class WordListItemViewModel
    {
        private readonly Action<Word>? selectEditMenu;

        public WordListItemViewModel(Word word, Action<Word>? selectEditMenu)
        {
            Word = word;
            this.selectEditMenu = selectEditMenu;
            EditCommand = new CustomCommand(o =>
            {
                if (o is Word w)
                {
                    selectEditMenu?.Invoke(w);
                }
                return Task.CompletedTask;
            }, null);
        }

        public Word Word { get; }
        public ICommand EditCommand { get; }
    }
}
