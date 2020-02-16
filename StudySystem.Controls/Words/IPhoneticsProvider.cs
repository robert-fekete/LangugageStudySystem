using System.Threading;
using System.Threading.Tasks;

namespace StudySystem.Controls.Words
{
    public interface IPhoneticsProvider
    {
        Task<string> LoadPhoneticsAsync(string keyWord, CancellationToken token = default);
    }
}
