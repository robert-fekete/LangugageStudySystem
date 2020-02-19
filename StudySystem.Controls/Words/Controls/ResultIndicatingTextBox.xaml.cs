using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;

namespace StudySystem.Controls.Words.Controls
{
    /// <summary>
    /// Interaction logic for ResultIndicatingTextBox.xaml
    /// </summary>
    internal partial class ResultIndicatingTextBox : UserControl, INotifyPropertyChanged
    {
        public ResultIndicatingTextBox()
        {
            InitializeComponent();
            ContentRoot.DataContext = this;
        }

        public bool SuccessShown => ResultIndicator == ResultIndicator.Success && InputField?.Text?.Length > 0;
        public bool WarningShown => ResultIndicator == ResultIndicator.Warning && InputField?.Text?.Length > 0;
        public bool ErrorShown => ResultIndicator == ResultIndicator.Error && InputField?.Text?.Length > 0;

        public string Text
        {
            get { return (string)GetValue(TextProperty); }
            set { SetValue(TextProperty, value); }
        }

        public static DependencyProperty TextProperty = DependencyProperty.Register(nameof(Text), typeof(string), 
            typeof(ResultIndicatingTextBox), new PropertyMetadata(null));


        public ResultIndicator ResultIndicator
        {
            get { return (ResultIndicator)GetValue(ResultIndicatorProperty); }
            set { SetValue(ResultIndicatorProperty, value); }
        }

        public static DependencyProperty ResultIndicatorProperty = DependencyProperty.Register(nameof(ResultIndicator), typeof(ResultIndicator),
            typeof(ResultIndicatingTextBox), new PropertyMetadata(ResultIndicator.None, new PropertyChangedCallback(IndicatorChanged)));


        private static void IndicatorChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var obj = (ResultIndicatingTextBox)d;
            if (obj == null)
            {
                return;
            }

            obj.OnPropertyChanged(nameof(SuccessShown));
            obj.OnPropertyChanged(nameof(WarningShown));
            obj.OnPropertyChanged(nameof(ErrorShown));
        }

        private void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }

    internal enum ResultIndicator
    {
        None = 0,
        Success = 1,
        Warning = 2,
        Error = 3
    }
}
