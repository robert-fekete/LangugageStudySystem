using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using StudySystem.Controls.Model;
using StudySystem.Primitives;

namespace StudySystem.Model
{
    public class WordsCollection : IWordsCollection
    {
        public Task AddWordAsync(string danishWord, string phonetics, string englishWord, string type, CancellationToken cancellationToken = default)
        {
            Words.Add(new Word(danishWord, englishWord, phonetics, type));

            return Task.CompletedTask;
        }

        public Task UpdateWordAsync(int id, string danishWord, string phonetics, string englishWord, string type, CancellationToken cancellationToken = default)
        {
            throw new System.NotImplementedException();
        }

        // TODO Move the Observable part to the View?
        public ObservableCollection<Word> Words { get; } = new ObservableCollection<Word>()
        {
            new Word ("jeg", "I", "JAJ", "noun"),
            new Word ("tale", "talk", "TALE", "verb"),
            new Word ("hvid", "white", "HVID", "color"),
            new Word ("du", "you", "DU", "noun"),
        };
    }
}
