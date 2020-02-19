using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Common.UserInterface.Log;

namespace StudySystem.Dictionaries
{
    internal class RetryHandler : DelegatingHandler
    {
        private readonly ILogger logger;
        private readonly int retry;

        public RetryHandler(HttpMessageHandler innerHandler, ILogger logger, int retry = 10)
            : base(innerHandler)
        {
            this.logger = logger;
            this.retry = retry;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Exception lastException = new HttpRequestException("Repeated unsuccesful responses.");
            for (int i = 0; i < retry; i++)
            {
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
                    await logger.LogDebugAsync($"Retrying message {i + 1}. time. Error: {ex.GetType().Name}: {ex.Message}");
                    lastException = ex;
                }
                catch (TaskCanceledException ex)
                {
                    await logger.LogDebugAsync($"Retrying message {i + 1}. time. Error: {ex.GetType().Name}: {ex.Message}");
                    lastException = ex;
                }
            }
            throw new InvalidOperationException($"Couldn't process request {request.RequestUri}.", lastException);
        }
    }
}
