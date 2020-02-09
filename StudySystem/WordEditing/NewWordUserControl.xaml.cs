using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace StudySystem.WordEditing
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
            DataContext = viewModel;
        }

        private void Grid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && (e.KeyboardDevice.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
            {
                if (viewModel.IsReadyToSubmit)
                {
                    viewModel.SaveTranslation(DanishTermTextBox.Text, EnglishTermTextBox.Text);
                    DanishTermTextBox.Focus();
                }
            }
        }

        private void Button_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (viewModel.IsReadyToSubmit)
                {
                    viewModel.SaveTranslation(DanishTermTextBox.Text, EnglishTermTextBox.Text);
                    DanishTermTextBox.Focus();
                }
            }
        }

        private void NavigateNextOnKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && (e.KeyboardDevice.Modifiers & ModifierKeys.Control) != ModifierKeys.Control)
            {
                MoveToNextUIElement(e);
            }
        }

        void MoveToNextUIElement(KeyEventArgs e)
        {
            var focusDirection = FocusNavigationDirection.Next;
            var request = new TraversalRequest(focusDirection);

            if (Keyboard.FocusedElement is UIElement elementWithFocus)
            {
                if (elementWithFocus.MoveFocus(request))
                {
                    e.Handled = true;
                }
            }
        }
    }
}
