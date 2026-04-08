// StatusColorConverter.cs
using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Markup;
using System.Windows.Media;

namespace Diplom_Robert
{
    public class StatusColorConverter : MarkupExtension, IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string status = value as string;
            if (string.IsNullOrEmpty(status))
                return new SolidColorBrush(Colors.Black);

            switch (status)
            {
                case "В эксплуатации":
                    return new SolidColorBrush(Colors.Green);
                case "На складе":
                    return new SolidColorBrush(Colors.Blue);
                case "В ремонте":
                    return new SolidColorBrush(Colors.Orange);
                case "Списано":
                case "Утеряно":
                    return new SolidColorBrush(Colors.Red);
                case "Резерв":
                    return new SolidColorBrush(Colors.Purple);
                case "Просрочен":
                    return new SolidColorBrush(Colors.DarkRed);
                case "Ожидает активации":
                    return new SolidColorBrush(Colors.Gray);
                case "На проверке":
                    return new SolidColorBrush(Colors.Goldenrod);
                case "Передано в другой отдел":
                    return new SolidColorBrush(Colors.Brown);
                default:
                    return new SolidColorBrush(Colors.Black);
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            return this;
        }
    }
}