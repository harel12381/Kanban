using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Frontend.ViewModel
{
    /// <summary>
    /// A converter that converts a string to a Visibility value.
    /// If the string is not null or empty, it returns Visibility.Visible.
    /// Otherwise, it returns Visibility.Collapsed.
    /// </summary>
    public class NotNullOrEmptyToVisibilityConverter : IValueConverter
    {
        /// <summary>
        /// Converts a value.
        /// </summary>
        /// <param name="value">The string to be checked.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the converter.</param>
        /// <returns>Visible if the string is not null or empty, otherwise Collapsed.</returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Check if the input string is not null or empty
            return !string.IsNullOrEmpty(value as string) ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>
        /// Converts a value back. This method is not implemented as it is not needed.
        /// </summary>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Conversion back is not supported
            throw new NotImplementedException();
        }
    }
}