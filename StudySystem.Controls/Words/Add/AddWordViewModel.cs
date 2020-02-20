using System;
using System.Threading.Tasks;
using System.Windows.Input;
using Common.UserInterface.Log;
using Common.UserInterface.Utils;
using StudySystem.Controls.Model;
using StudySystem.Controls.Words.Common;

namespace StudySystem.Controls.Words.Add
{
    // TODO Don't allow adding duplicate
    // TODO Save button is weirdly not activated, until "up arrow" or some non-input
    internal class AddWordViewModel
    {
        private readonly IWordsCollection wordCollection;
        private readonly ILogger logger;

        public AddWordViewModel(
            IWordsCollection wordCollection,
            DictionaryEntryViewModel dictionaryEntryViewModel,
            ILogger logger)
        {
            this.wordCollection = wordCollection;
            DictionaryEntryViewModel = dictionaryEntryViewModel;
            DictionaryEntryViewModel.IsInteractive = true;
            this.logger = logger;

            SaveCommand = new CustomCommand(SaveWordsAsync, CanSaveWords, logger);
        }

        public ICommand SaveCommand { get; }
        public DictionaryEntryViewModel DictionaryEntryViewModel { get; }

        private bool CanSaveWords(object obj)
        {
            return DictionaryEntryViewModel.IsReady;
        }

        private async Task SaveWordsAsync(object? _ = null)
        {
            try
            {
                var word = DictionaryEntryViewModel.CreateWord();
                await wordCollection.AddWordAsync(word);
                await logger.LogInfoAsync($"New translation is added '{word.Danish}' [{word.Phonetics}]: '{word.English}' ({word.Type})");

                DictionaryEntryViewModel.Reset();
            }
            catch(Exception ex)
            {
                await logger.LogErrorAsync("Error while saving translation.", ex);
            }
        }
    }
}
