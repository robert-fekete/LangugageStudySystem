using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace StudySystem.Dictionaries
{
    internal class MyHttpClient : IHttpClient
    {
        private readonly HttpClient httpClient;

        public MyHttpClient(RetryHandler retryHandler)
        {
            httpClient = new HttpClient(retryHandler);
        }

        public async Task<string> GetPageAsync(string url, CancellationToken token)
        {
            var response = await httpClient.GetAsync(url, token);

            var content = await response.Content.ReadAsStringAsync();

            var decodedContent = HttpUtility.HtmlDecode(content);
            return decodedContent;
        }
    }
}
