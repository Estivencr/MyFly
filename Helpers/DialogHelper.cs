using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;


namespace MyFly.Helpers
{
    //usaremos DialigHelper para mostrar los diferentes mensajes con los messagebox
    public static class DialogHelper
    {
        public static void MostrarExito(string mensaje, string titulo = "Operación Exitosa")
        {
            MessageBox.Show(mensaje, titulo, MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public static void MostrarError(string mensaje, string titulo = "Error")
        {
            MessageBox.Show(mensaje, titulo, MessageBoxButton.OK, MessageBoxImage.Error);
        }

        public static void MostrarAdvertencia(string mensaje, string titulo = "Advertencia")
        {
            MessageBox.Show(mensaje, titulo, MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        public static void MostrarInformacion(string mensaje, string titulo = "Información")
        {
            MessageBox.Show(mensaje, titulo, MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public static bool MostrarConfirmacion(string mensaje, string titulo = "Confirmar")
        {
            MessageBoxResult resultado = MessageBox.Show(
                mensaje,
                titulo,
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
            );

            return resultado == MessageBoxResult.Yes;
        }

        public static bool MostrarConfirmacionAdvertencia(string mensaje, string titulo = "Advertencia")
        {
            MessageBoxResult resultado = MessageBox.Show(
                mensaje,
                titulo,
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning
            );

            return resultado == MessageBoxResult.Yes;
        }
    }
}
