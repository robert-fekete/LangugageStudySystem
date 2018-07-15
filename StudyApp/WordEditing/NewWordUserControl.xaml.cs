using System.Diagnostics;
using System.Windows.Controls;
using System.Windows.Input;

namespace StudyApp.WordEditing
{
    /// <summary>
    /// Interaction logic for NewWordUserControl.xaml
    /// </summary>
    public partial class NewWordUserControl : UserControl
    {
        private readonly NewWordViewModel viewModel;
        public NewWordUserControl()
        {
            InitializeComponent();

            viewModel = new NewWordViewModel();
            viewModel.PropertyChanged += ViewModel_PropertyChanged;
            viewModel.DanishLoader.PropertyChanged += DanishLoader_PropertyChanged;
            DataContext = viewModel;
        }

        private void ViewModel_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(viewModel.WordTypes))
            {
                WordTypes.SelectedIndex = 0;
            }
        }

        private void DanishLoader_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            Debug.WriteLine(e.PropertyName);
            if (e.PropertyName == nameof(viewModel.DanishLoader.Types))
            {
                DanishWordTypes.SelectedIndex = 0;
            }
        }

        private void Grid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && (e.KeyboardDevice.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
            {
                viewModel.SaveTranslation(DanishWordTextBox.Text, EnglishWordTextBox.Text);
                DanishWordTextBox.Focus();
            }
        }
    }
}
