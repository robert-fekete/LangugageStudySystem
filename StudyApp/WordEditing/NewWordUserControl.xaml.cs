using System.Windows.Controls;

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
            DataContext = viewModel;
        }

        private void ViewModel_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(viewModel.WordTypes))
            {
                WordTypes.SelectedIndex = 0;
            }
        }
    }
}
