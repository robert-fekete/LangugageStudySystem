using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace StudySystem.Controls.Converters
{
    internal class IntToVisibility : IValueConverter
    {
        public int VisibleValue { get; set; }
        public bool GreaterThan { get; set; } = false;

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var intValue = (int?)value;
            if (intValue == null)
            {
                return Visibility.Hidden;
            }

            if (intValue.Value < VisibleValue)
            {
                return Visibility.Hidden;
            }
            else if(intValue.Value == VisibleValue)
            {
                return Visibility.Visible;
            }
            else
            {
                return GreaterThan ? Visibility.Visible : Visibility.Hidden;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}

