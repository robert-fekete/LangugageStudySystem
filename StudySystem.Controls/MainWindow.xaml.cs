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
        internal MainWindow(MainWindowViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}
