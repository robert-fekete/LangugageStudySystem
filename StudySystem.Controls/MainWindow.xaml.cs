using System.Windows;
using StudySystem.Controls.Model;

namespace StudySystem.Controls
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow(IWordsCollection wordsCollection)
        {
            InitializeComponent();
            DataContext = new MainWindowViewModel(wordsCollection);
        }
    }
}
