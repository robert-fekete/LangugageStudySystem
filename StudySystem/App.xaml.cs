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

        // TODO Fix focus issues with AddWordUserControl
        // TODO Fix memory leak with large imports
        // TODO Refactor the import stuff into an Importer.cs from the ImportViewModel
        // TODO Refactor NewWord control to use data templates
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

            services.AddSingleton<OrdnetClient>();
            services.AddSingleton<IDanishTypeProvider>(sp => sp.GetRequiredService<OrdnetClient>());
            services.AddSingleton<IPhoneticsProvider>(sp => sp.GetRequiredService<OrdnetClient>());
            services.AddSingleton<IEnglishTypeProvider, OxfordClient>();

            services.RegisterServices();
        }
    }
}
