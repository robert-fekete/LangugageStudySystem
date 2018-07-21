using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace StudySystem
{
    public interface IDictionaryClient
    {
        Task<IEnumerable<WordType>> GetWordTypesAsync(string keyWord, CancellationToken token);
    }
}