using System.Threading;
using System.Threading.Tasks;

namespace StudySystem.Dictionaries
{
    internal interface IHttpClient
    {
        Task<string> GetPageAsync(string url, CancellationToken token);
    }
}