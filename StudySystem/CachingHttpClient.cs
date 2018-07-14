using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace StudySystem
{
    internal class CachingHttpClient
    {
        private readonly int retry;
        private readonly IDictionary<string, string> cache = new Dictionary<string, string>();

        public CachingHttpClient(int retry = 10)
        {
            this.retry = retry;
        }

        internal async Task<string> GetPageAsync(string url)
        {
            if (cache.ContainsKey(url))
            {
                return cache[url];
            }

            using (var client = new HttpClient())
            {
                var result = await GetStringWithRetry(url, async (u) =>
                {
                    var response = await client.GetAsync(u);

                    response.EnsureSuccessStatusCode();

                    var rawData = await client.GetByteArrayAsync(u);
                    var content = Encoding.UTF8.GetString(rawData, 0, rawData.Length - 1);
                    return content;
                });

                var decodedResult = HttpUtility.HtmlDecode(result);
                cache[url] = decodedResult;
                return cache[url];
            }
        }

        private Task<string> GetStringWithRetry(string url, Func<string, Task<string>> action)
        {
            Exception lastException = null;
            for (int i = 0; i < retry; i++)
            {
                try
                {
                    return action(url);
                }
                catch(Exception ex)
                {
                    Console.WriteLine($"{ex.GetType().Name}: {ex.Message}");
                    lastException = ex;
                }
            }
            throw new WebException($"Downloading {url} failed", lastException);
        }
    }
}
