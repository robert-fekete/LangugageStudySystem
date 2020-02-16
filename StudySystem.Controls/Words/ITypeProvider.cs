using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace StudySystem.Controls.Words
{
    public interface ITypeProvider
    {
        Task<IReadOnlyCollection<string>> LoadWordTypesAsync(string keyWord, CancellationToken token = default);
    }

    // These interfaces are needed, so I can wire up two different implementation of the same interface for the given two use case
    public interface IDanishTypeProvider : ITypeProvider { }
    public interface IEnglishTypeProvider : ITypeProvider { }
}