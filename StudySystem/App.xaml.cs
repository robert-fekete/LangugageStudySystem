using System.Windows;
using StudySystem.Controls;
using StudySystem.Model;
using StudySystem.WordParsers;

namespace StudySystem
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        // TODO Save button doesn't work on click, only on 'Enter'
        // TODO Refactor NewWord control to use data templates
        // TODO Refactor NewWord control to not rely on ViewModel so weirdly
        // TODO Adding word UI is sluggish. Is something happening on the UI thread?
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            var wordsCollection = new WordsCollection();
            var importParser = new[]
            {
                new AnkiWordParser(),
            };
            var window = new MainWindow(wordsCollection, importParser);
            window.Show();
        }
    }
}
