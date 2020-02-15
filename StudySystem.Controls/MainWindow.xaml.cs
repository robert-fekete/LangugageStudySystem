using System.Collections.Generic;
using System.Windows;
using StudySystem.Controls.Model;
using StudySystem.Controls.Words.Import;

namespace StudySystem.Controls
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow(IWordsCollection wordsCollection, IEnumerable<IWordParser> importParsers)
        {
            InitializeComponent();
            DataContext = new MainWindowViewModel(wordsCollection, importParsers);
        }
    }
}
