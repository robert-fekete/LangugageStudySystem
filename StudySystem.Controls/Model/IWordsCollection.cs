using System.Threading.Tasks;
using StudySystem.Primitives;

namespace StudySystem.Controls.Model
{
    public interface IWordsCollection
    {
        System.Collections.ObjectModel.ObservableCollection<Word> Words { get; }

        Task AddWordAsync(string danish, string english, string type);
    }
}
