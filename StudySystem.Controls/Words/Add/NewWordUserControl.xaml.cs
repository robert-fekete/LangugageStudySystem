using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace StudySystem.Controls.Words.Add
{
    /// <summary>
    /// Interaction logic for NewWordUserControl.xaml
    /// </summary>
    public partial class NewWordUserControl : UserControl
    {
        // TODO Fix focus... :/ 
        public NewWordUserControl()
        {
            InitializeComponent();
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
