using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFly.Constants
{
    public static class ConfiguracionVuelo
    {

        // Usaremos esta clase para dejar constantes, número de filas, columnas, entre otras como colores
        public const int NUMERO_FILAS = 10;

        public static readonly string[] COLUMNAS = { "A", "B", "C", "D" };

        //columna del pasillo
        public const string COLUMNA_ANTES_PASILLO = "B";

        //Colores
        public static class Colores
        {
            public const string DISPONIBLE = "#27AE60";
            public const string RESERVADO = "#E74C3C";
            public const string SELECCIONADO = "#3498DB";
            public const string BORDE_DISPONIBLE = "#229954";
            public const string BORDE_RESERVADO = "#C0392B";
            public const string BORDE_SELECCIONADO = "#2980B9";
        }
    }
}
