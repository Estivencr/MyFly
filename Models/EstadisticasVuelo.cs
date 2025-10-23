using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFly.Models
{
    //Para las estadisticas; num de sillas, cantidad disponible, etc
    public class EstadisticasVuelo
    {
        public int TotalAsientos { get; set; }
        public int AsientosDisponibles { get; set; }
        public int AsientosReservados { get; set; }
        public double PorcentajeOcupacion => TotalAsientos > 0
            ? (AsientosReservados * 100.0 / TotalAsientos)
            : 0;
    }
}
