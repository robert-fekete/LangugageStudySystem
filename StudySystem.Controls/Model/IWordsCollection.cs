using System.Threading;
using System.Threading.Tasks;
using StudySystem.Primitives;

namespace StudySystem.Controls.Model
{
    public interface IWordsCollection
    {
        System.Collections.ObjectModel.ObservableCollection<Word> Words { get; }

        Task AddWordAsync(string danishWord, string phonetics, string englishWord, string type, CancellationToken cancellationToken = default);
        Task UpdateWordAsync(int id, string danishWord, string phonetics, string englishWord, string type, CancellationToken cancellationToken = default);
    }
}
