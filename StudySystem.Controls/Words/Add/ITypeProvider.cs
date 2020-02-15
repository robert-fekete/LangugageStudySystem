using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace StudySystem.Controls.Words.Add
{
    public interface ITypeProvider
    {
        Task<IReadOnlyCollection<string>> LoadWordTypesAsync(string keyWord, CancellationToken token = default);
    }
}