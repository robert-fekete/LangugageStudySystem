using System;
using System.Globalization;
using System.Windows.Data;

namespace StudySystem.Controls.Converters
{
    internal class IntToBoolConverter : IValueConverter
    {
        public int Threshold { get; set; }
        public bool GreaterThan { get; set; } = false;

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var intValue = (int?)value;
            if (intValue == null)
            {
                return false;
            }

            if (GreaterThan)
            {
                return intValue >= Threshold;
            }
            else
            {
                return intValue == Threshold;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
