using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace MES.DeskApp.Upgrade.Converters
{
    public class StringToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is not string colorStr || string.IsNullOrWhiteSpace(colorStr))
                return Brushes.Transparent;

            try
            {
                // 这里出来的是 System.Windows.Media.Color（WPF原生）
                var color = (Color)ColorConverter.ConvertFromString(colorStr)!;
                return new SolidColorBrush(color);
            }
            catch
            {
                return Brushes.Transparent;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
}
