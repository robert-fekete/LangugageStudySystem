using Microsoft.Extensions.DependencyInjection;
using StudySystem.Controls.Words;
using StudySystem.Controls.Words.Add;
using StudySystem.Controls.Words.Common;
using StudySystem.Controls.Words.Edit;
using StudySystem.Controls.Words.Import;
using StudySystem.Controls.Words.List;

namespace StudySystem.Controls
{
    public static class ServiceCollectionExtensions
    {
        public static void RegisterControls(this IServiceCollection services)
        {
            services.AddSingleton(sp =>
            {
                var viewModel = sp.GetRequiredService<MainWindowViewModel>();
                return new MainWindow(viewModel);
            });

            services.AddSingleton<MainWindowViewModel>();
            services.AddSingleton<WordsMenuViewModel>();

            services.AddSingleton<AddWordViewModel>();
            services.AddSingleton<DictionaryEntryViewModel>();
            services.AddSingleton<DictionaryEntryViewModelFactory>();
            services.AddSingleton<ImportWordsViewModel>();
            services.AddSingleton<WordListViewModel>();
            services.AddSingleton<EditWordViewModel>();
        }
    }
}
