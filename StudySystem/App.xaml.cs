using System;
using System.Windows;
using Common.UserInterface.Log;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StudySystem.Controls;
using StudySystem.Controls.Model;
using StudySystem.Controls.Words;
using StudySystem.Controls.Words.Import;
using StudySystem.Dictionaries;
using StudySystem.Model;
using StudySystem.WordParsers;

namespace StudySystem
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private IServiceProvider? serviceProvider;

        private IConfigurationRoot? configuration;

        // TODO Save button doesn't work on click, only on 'Enter'
        // TODO Refactor NewWord control to use data templates
        // TODO Refactor NewWord control to not rely on ViewModel so weirdly
        // TODO Adding word UI is sluggish. Is something happening on the UI thread?
        protected override void OnStartup(StartupEventArgs e)
        {
            //var builder = new ConfigurationBuilder()
            // .SetBasePath(Directory.GetCurrentDirectory())
            // .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            //configuration = builder.Build();

            var serviceCollection = new ServiceCollection();
            ConfigureServices(serviceCollection);

            serviceProvider = serviceCollection.BuildServiceProvider();

            var window = serviceProvider.GetRequiredService<MainWindow>();
            window.Show();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            services.AddSingleton(sp => new Logger(@".\Application.log"));
            services.AddSingleton<ILogger>(sp => sp.GetRequiredService<Logger>());

            services.AddSingleton<IWordsCollection, WordsCollection>();

            services.AddSingleton<IWordParser, AnkiWordParser>();

            services.AddSingleton<IDanishTypeProvider, OrdnetClient>();
            services.AddSingleton<IEnglishTypeProvider, OxfordClient>();

            services.RegisterServices();
        }
    }
}
