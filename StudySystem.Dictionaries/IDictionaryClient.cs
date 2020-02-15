using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace StudySystem.Dictionaries
{
    public interface IDictionaryClient
    {
        Task<IReadOnlyCollection<string>> LoadWordTypesAsync(string keyWord, CancellationToken token = default);
    }
}