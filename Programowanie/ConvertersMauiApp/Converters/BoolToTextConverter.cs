using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace ConvertersMauiApp.Converters
{
    public class BoolToTextConverter : IValueConverter
    {
        public string TrueMessage { get; set; }
        public string FalseMessage { get; set; }

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value == null
                || value is not bool isChecked
                /*|| parameter == null
                || parameter is not string variant*/)
                return Binding.DoNothing;

            if (isChecked)
                return TrueMessage;
            else
                return FalseMessage;

            /*
            if (variant == "0")
            {
                if (isChecked)
                    return "Dziękuję";
                else
                    return "Szkoda :(";
            }
            if (variant == "1")
            {
                if (isChecked)
                    return "Pełnoletni";
                else
                    return "Niepełnoletni";
            }
            */
            return Binding.DoNothing;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
