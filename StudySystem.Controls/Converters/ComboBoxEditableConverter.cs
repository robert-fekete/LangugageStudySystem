using System;
using System.Globalization;
using System.Windows.Data;

namespace StudySystem.Controls.Converters
{
    internal class ComboBoxEditableConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var values = value as System.Collections.Generic.List<string>;

            return values != null && values.Count > 1;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
