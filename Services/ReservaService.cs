using MyFly.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static MyFly.Services.ReservaService;

namespace MyFly.Services
{
    //implementación de la interfaz, para pintar todo lo de la vista,
    public class ReservaService : IReservaService
    {
        private List<Asiento> _asientos;
        private int _numeroFilas;
        private string[] _columnas;

        public ReservaService()
        {
            _asientos = new List<Asiento>();
        }

        public void InicializarSistema(int numeroFilas, string[] columnas)
        {
            _numeroFilas = numeroFilas;
            _columnas = columnas;
            _asientos.Clear();

            for (int fila = 1; fila <= numeroFilas; fila++)
            {
                foreach (string columna in columnas)
                {
                    _asientos.Add(new Asiento
                    {
                        Numero = $"{fila}{columna}",
                        EstaReservado = false,
                        NombrePasajero = string.Empty,
                        EstaSeleccionado = false,
                        EspacioDespues = columna == "B" // Espacio pasillo después de columna B
                    });
                }
            }
        }

        public List<Asiento> ObtenerTodosLosAsientos()
        {
            return _asientos;
        }

        public List<FilaAsientos> ObtenerAsientosPorFilas()
        {
            var filas = new List<FilaAsientos>();

            for (int fila = 1; fila <= _numeroFilas; fila++)
            {
                var asientosFila = new List<Asiento>();

                // Buscar asientos por cada columna en orden
                foreach (string columna in _columnas)
                {
                    string numeroAsiento = $"{fila}{columna}";
                    var asiento = _asientos.FirstOrDefault(a => a.Numero == numeroAsiento);
                    if (asiento != null)
                    {
                        asientosFila.Add(asiento);
                    }
                }

                filas.Add(new FilaAsientos
                {
                    NumeroFila = fila,
                    Asientos = asientosFila
                });
            }

            return filas;
        }

        public List<Asiento> ObtenerAsientosReservados()
        {
            return _asientos
                .Where(a => a.EstaReservado)
                .OrderBy(a => a.Numero)
                .ToList();
        }

        public ResultadoOperacion RealizarReserva(Asiento asiento, string nombrePasajero)
        {
            // Validaciones
            if (asiento == null)
            {
                return ResultadoOperacion.Error("El asiento seleccionado no es válido.");
            }

            if (string.IsNullOrWhiteSpace(nombrePasajero))
            {
                return ResultadoOperacion.Error("Debe ingresar el nombre del pasajero.");
            }

            if (asiento.EstaReservado)
            {
                return ResultadoOperacion.Error($"El asiento {asiento.Numero} ya está reservado.");
            }

            // Realizar la reserva
            asiento.EstaReservado = true;
            asiento.NombrePasajero = nombrePasajero.Trim();
            asiento.EstaSeleccionado = false;

            return ResultadoOperacion.Exito(
                $"✅ Reserva realizada exitosamente!\n\nAsiento: {asiento.Numero}\nPasajero: {nombrePasajero}",
                asiento
            );
        }

        public ResultadoOperacion CancelarReserva(Asiento asiento)
        {
            // Validaciones
            if (asiento == null)
            {
                return ResultadoOperacion.Error("El asiento seleccionado no es válido.");
            }

            if (!asiento.EstaReservado)
            {
                return ResultadoOperacion.Error($"El asiento {asiento.Numero} no tiene una reserva activa.");
            }

            // Guardar info antes de cancelar
            string nombrePasajero = asiento.NombrePasajero;

            // Cancelar la reserva
            asiento.EstaReservado = false;
            asiento.NombrePasajero = string.Empty;
            asiento.EstaSeleccionado = false;

            return ResultadoOperacion.Exito(
                $"✅ Reserva cancelada exitosamente!\n\nAsiento: {asiento.Numero}\nPasajero: {nombrePasajero}",
                asiento
            );
        }

        public void ReiniciarSistema()
        {
            foreach (var asiento in _asientos)
            {
                asiento.EstaReservado = false;
                asiento.NombrePasajero = string.Empty;
                asiento.EstaSeleccionado = false;
            }
        }

        public EstadisticasVuelo ObtenerEstadisticas()
        {
            int total = _asientos.Count;
            int reservados = _asientos.Count(a => a.EstaReservado);

            return new EstadisticasVuelo
            {
                TotalAsientos = total,
                AsientosReservados = reservados,
                AsientosDisponibles = total - reservados
            };
        }

        public Asiento BuscarAsiento(string numero)
        {
            return _asientos.FirstOrDefault(a => a.Numero == numero);
        }
    }
}
