using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace ConvertersMauiApp.Converters
{
    public class RgbToColorConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values == null
                || values.Length != 3
                || values[0] == null
                || values[1] == null
                || values[2] == null)
                return Binding.DoNothing;

            int red = (int)(double)values[0];
            int green = (int)(double)values[1];
            int blue = (int)(double)values[2];

            return new Color(red, green, blue);
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            if (value == null
                || value is not Color color)
                return [Binding.DoNothing, Binding.DoNothing, Binding.DoNothing];

            int red = (int)(color.Red * 255);
            int green = (int)(color.Green * 255);
            int blue = (int)(color.Blue * 255);

            /*
            object[] tab = new object[3];
            tab[0] = red;
            tab[1] = green;
            tab[2] = blue;
            */

            object[] tab = [red, green, blue]; 
            return tab;

            
        }
    }
}
