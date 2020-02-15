using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace StudySystem.Model
{
    public class WordsCollection
    {
        public Task AddWordAsync(string danishWord, string englishWord, string type)
        {
            Words.Add(new Word(danishWord, englishWord, ""));

            return Task.CompletedTask;
        }

        // TODO Move the Observable part to the View?
        public ObservableCollection<Word> Words = new ObservableCollection<Word>()
        {
            new Word ("jeg", "I", "JAJ"),
        };
    }
}
