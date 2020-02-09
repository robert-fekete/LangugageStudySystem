using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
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

        internal async Task<string> GetPageAsync(string url, CancellationToken token)
        {
            if (cache.ContainsKey(url))
            {
                return cache[url];
            }

            using (var client = new HttpClient(new RetryHandler(new HttpClientHandler(), retry)))
            {
                var response = await client.GetAsync(url, token);

                var content = await response.Content.ReadAsStringAsync();

                var decodedContent = HttpUtility.HtmlDecode(content);
                cache[url] = decodedContent;

                return cache[url];
            }
        }
    }
}
