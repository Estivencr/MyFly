using MyFly.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFly.Services
{
    public interface IReservaService
    {
        //inicializa
        void InicializarSistema(int numeroFilas, string[] columnas);

        //dibujar los asientos
        List<Asiento> ObtenerTodosLosAsientos();

        //los organiza
        List<FilaAsientos> ObtenerAsientosPorFilas();

        
        List<Asiento> ObtenerAsientosReservados();

        //reservar un asiento y el otro lo cancela
        ResultadoOperacion RealizarReserva(Asiento asiento, string nombrePasajero);

    
        ResultadoOperacion CancelarReserva(Asiento asiento);

        //borrar todas las reservaciones
        void ReiniciarSistema();

        //pinta los asientos ocupados 
        EstadisticasVuelo ObtenerEstadisticas();

        
        Asiento BuscarAsiento(string numero);
    }
}
