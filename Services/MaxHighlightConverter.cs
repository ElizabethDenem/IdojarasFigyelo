using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace IdojarasFigyelo
{
    public class MaxHighlightConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length < 2 || values[0] == null || values[1] == null)
                return Brushes.Transparent;

            if (double.TryParse(values[0].ToString(), out double indoor) &&
                double.TryParse(values[1].ToString(), out double outdoor))
            {
                bool isIndoor = parameter?.ToString() == "Indoor";
                bool isOutdoor = parameter?.ToString() == "Outdoor";

                if (isIndoor && indoor > outdoor)
                    return Brushes.LightGreen;
                if (isOutdoor && outdoor > indoor)
                    return Brushes.LightGreen;
            }

            return Brushes.Transparent;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

}
