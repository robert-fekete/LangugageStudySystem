using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace StudySystem.Dictionaries
{
    internal class CachingHttpClient : IDisposable, IHttpClient
    {
        private readonly IDictionary<string, string> cache = new Dictionary<string, string>();
        private readonly IHttpClient httpClient;

        public CachingHttpClient(IHttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<string> GetPageAsync(string url, CancellationToken token)
        {
            if (cache.ContainsKey(url))
            {
                return cache[url];
            }
            cache[url] = await httpClient.GetPageAsync(url, token);

            return cache[url];
        }

        public void Dispose()
        {
            cache.Clear();
        }
    }
}
