using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace MyFly.Converters
{
    // Convertidor para agregar espacio entre columnas de asientos (pasillo)
    public class EspacioConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool espacioDespues && espacioDespues)
            {
                return new Thickness(5, 5, 25, 5); // Espacio extra a la derecha pal pasillo
            }
            return new Thickness(5); // Espacio normal
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException("EspacioConverter solo soporta conversión unidireccional.");
        }
    }
}
