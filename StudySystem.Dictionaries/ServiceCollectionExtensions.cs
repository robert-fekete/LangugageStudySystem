using System.Net.Http;
using Microsoft.Extensions.DependencyInjection;
using StudySystem.Controls.Words;

namespace StudySystem.Dictionaries
{
    public static class ServiceCollectionExtensions
    {
        public static void RegisterDictionary(this IServiceCollection services)
        {
            services.AddSingleton<HttpMessageHandler, HttpClientHandler>();
            services.AddSingleton<RetryHandler>();
            services.AddTransient<IHttpClient, MyHttpClient>();

            services.AddSingleton<OrdnetClient>();
            services.AddSingleton<IDanishTypeProvider>(sp => sp.GetRequiredService<OrdnetClient>());
            services.AddSingleton<IPhoneticsProvider>(sp => sp.GetRequiredService<OrdnetClient>());
            services.AddSingleton<IEnglishTypeProvider, OxfordClient>();
        }
    }
}
