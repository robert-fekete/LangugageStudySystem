using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace StudySystem.Dictionaries
{
    internal class RetryHandler : DelegatingHandler
    {
        private readonly int retry;
        public RetryHandler(HttpMessageHandler innerHandler, int retry)
            : base(innerHandler)
        {
            this.retry = retry;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Exception lastException = new HttpRequestException("Repeated unsuccesful responses.");
            for (int i = 0; i < retry; i++)
            {
                // Possible wait between retries? 
                try
                {
                    var response = await base.SendAsync(request, cancellationToken);
                    if (response.IsSuccessStatusCode)
                    {
                        return response;
                    }
                    if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    {
                        throw new InvalidOperationException($"{request.RequestUri} not found: 404");
                    }
                }
                catch (HttpRequestException ex)
                {
                    Console.WriteLine($"{ex.GetType().Name}: {ex.Message}");
                    lastException = ex;
                }
                catch (TaskCanceledException ex)
                {
                    Console.WriteLine($"{ex.GetType().Name}: {ex.Message}");
                    lastException = ex;
                }
            }
            throw new InvalidOperationException($"Couldn't process request {request.RequestUri}.", lastException);
        }
    }
}
