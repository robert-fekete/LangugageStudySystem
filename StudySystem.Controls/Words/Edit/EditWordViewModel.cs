using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using Common.UserInterface.Log;
using Common.UserInterface.Utils;
using StudySystem.Controls.Model;
using StudySystem.Primitives;

namespace StudySystem.Controls.Words.Edit
{
    internal class EditWordViewModel
    {
        private readonly IWordsCollection wordCollection;
        private readonly ILogger logger;
        private readonly TimeSpan UpdateTimeout = TimeSpan.FromMinutes(2);

        private Word? word;
        
        public EditWordViewModel(IWordsCollection wordCollection, ILogger logger)
        {
            SaveCommand = new CustomCommand(SaveWord, logger);
            this.wordCollection = wordCollection;
            this.logger = logger;
        }

        public Action? SelectListMenu { get; set; }
        public ICommand SaveCommand { get; set; }
        public string? Danish { get; set; }
        public string? English { get; set; }
        public string? Type { get; set; }
        public string? Phonetics { get; set; }
        internal void SetWord(Word word)
        {
            this.word = word;
            Danish = word.Danish;
            English = word.English;
            Type = word.Type;
            Phonetics = word.Phonetics;
        }

        private async Task SaveWord(object _)
        {
            if (Danish is null || English is null || Phonetics is null || Type is null || word is null)
            {
                return;
            }

            await logger.LogInfoAsync($"Editing word: {word.Danish}");
            await logger.LogDebugAsync($"Old value: {word.Danish}, New value: {Danish}");
            await logger.LogDebugAsync($"Old value: {word.English}, New value: {English}");
            await logger.LogDebugAsync($"Old value: {word.Type}, New value: {Type}");
            await logger.LogDebugAsync($"Old value: {word.Phonetics}, New value: {Phonetics}");

            using (var cancellationTokenSource = new CancellationTokenSource(UpdateTimeout))
            {
                await wordCollection.UpdateWordAsync(word.Id, Danish, English, Phonetics, Type, cancellationTokenSource.Token);
            }

            SelectListMenu?.Invoke();
            return;
        }
    }
}
