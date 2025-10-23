using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFly.Models
{
    //Clase para definir el estado de la transacción del asiento
    public class ResultadoOperacion
    {
        public bool Exitoso { get; set; }
        public string Mensaje { get; set; }
        public Asiento AsientoAfectado { get; set; }

        public static ResultadoOperacion Exito(string mensaje, Asiento asiento = null)
        {
            return new ResultadoOperacion
            {
                Exitoso = true,
                Mensaje = mensaje,
                AsientoAfectado = asiento
            };
        }

        public static ResultadoOperacion Error(string mensaje)
        {
            return new ResultadoOperacion
            {
                Exitoso = false,
                Mensaje = mensaje,
                AsientoAfectado = null
            };
        }
    }
}
