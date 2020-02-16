using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace StudySystem.Controls.Converters
{
    // TODO Move converters to Common.UserInterface
    internal class BoolToVisibilityConverter : IValueConverter
    {
        public Visibility TrueVisibility { get; set; }
        public Visibility FalseVisibility { get; set; }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var visible = (bool)value;
            if (visible)
            {
                return TrueVisibility;
            }
            else
            {
                return FalseVisibility;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}

