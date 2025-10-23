using MyFly.Constants;
using MyFly.Helpers;
using MyFly.Models;
using MyFly.Services;
using System;
using System.Windows;
using System.Windows.Controls;

namespace SistemaReservasVuelos
{
    
    public partial class MainWindow : Window
    {
        private readonly IReservaService _reservaService;
        private Asiento _asientoSeleccionado;

        public MainWindow()
        {
            InitializeComponent();

            // Inicializar el servicio
            _reservaService = new ReservaService();

            // Inicializar el sistema
            InicializarSistema();
        }

        //obtener filas y columnas (no se cuanto tiene una avineta, creo que 10 filas)
        private void InicializarSistema()
        {
            try
            {
                _reservaService.InicializarSistema(
                    ConfiguracionVuelo.NUMERO_FILAS,
                    ConfiguracionVuelo.COLUMNAS
                );

                _asientoSeleccionado = null;
                ActualizarInterfaz();
            }
            catch (Exception ex)
            {
                DialogHelper.MostrarError(
                    $"Error al inicializar el sistema: {ex.Message}",
                    "Error de Inicialización"
                );
            }
        }

        //poner todo en la interfaz de usuario
        private void ActualizarInterfaz()
        {
            try
            {
                // Organizar asientos por filas
                var filas = _reservaService.ObtenerAsientosPorFilas();
                AsientosPanel.ItemsSource = null;
                AsientosPanel.ItemsSource = filas;

                // Actualizar estadísticas
                var estadisticas = _reservaService.ObtenerEstadisticas();
                TxtTotalAsientos.Text = estadisticas.TotalAsientos.ToString();
                TxtDisponibles.Text = estadisticas.AsientosDisponibles.ToString();
                TxtReservados.Text = estadisticas.AsientosReservados.ToString();

                // Actualizar lista de reservas
                var reservasActivas = _reservaService.ObtenerAsientosReservados();
                ListaReservas.ItemsSource = null;
                ListaReservas.ItemsSource = reservasActivas;

                // Actualizar estado de los botones
                ActualizarBotones();
            }
            catch (Exception ex)
            {
                DialogHelper.MostrarError(
                    $"Error al actualizar la interfaz: {ex.Message}",
                    "Error"
                );
            }
        }

        //segun el estado del asiento activar o desactivar el txtBox y botones
        private void ActualizarBotones()
        {
            if (_asientoSeleccionado == null)
            {
                BtnReservar.IsEnabled = false;
                BtnCancelar.IsEnabled = false;
                TxtAsientoSeleccionado.Text = "Ninguno";
                TxtNombrePasajero.Text = string.Empty;
                TxtNombrePasajero.IsEnabled = false;
            }
            else
            {
                TxtAsientoSeleccionado.Text = _asientoSeleccionado.Numero;

                if (_asientoSeleccionado.EstaReservado)
                {
                    // Asiento reservado -> solo permitir cancelar
                    BtnReservar.IsEnabled = false;
                    BtnCancelar.IsEnabled = true;
                    TxtNombrePasajero.Text = _asientoSeleccionado.NombrePasajero;
                    TxtNombrePasajero.IsEnabled = false;
                }
                else
                {
                    // Asiento disponible -> solo permitir reservar
                    BtnReservar.IsEnabled = true;
                    BtnCancelar.IsEnabled = false;
                    TxtNombrePasajero.Text = string.Empty;
                    TxtNombrePasajero.IsEnabled = true;
                    TxtNombrePasajero.Focus();
                }
            }
        }

        
        private void AsientoClick(object sender, RoutedEventArgs e)
        {
            try
            {
                Button btn = sender as Button;
                if (btn == null) return;

                Asiento asiento = btn.Tag as Asiento;
                if (asiento == null) return;

                // si cambiamos de asiento deseleccionar el anterior al que le dimos click
                if (_asientoSeleccionado != null)
                {
                    _asientoSeleccionado.EstaSeleccionado = false;
                }

                // Seleccionar el nuevo asiento
                _asientoSeleccionado = asiento;
                _asientoSeleccionado.EstaSeleccionado = true;

                ActualizarInterfaz();
            }
            catch (Exception ex)
            {
                DialogHelper.MostrarError(
                    $"Error al seleccionar el asiento: {ex.Message}",
                    "Error"
                );
            }
        }

        
        private void RealizarReserva(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_asientoSeleccionado == null)
                {
                    DialogHelper.MostrarAdvertencia(
                        "Por favor selecciona un asiento.",
                        "Asiento No Seleccionado"
                    );
                    return;
                }

                string nombrePasajero = TxtNombrePasajero.Text.Trim();

                if (string.IsNullOrEmpty(nombrePasajero))
                {
                    DialogHelper.MostrarAdvertencia(
                        "Por favor ingresa el nombre del pasajero.",
                        "Nombre Requerido"
                    );
                    TxtNombrePasajero.Focus();
                    return;
                }

                // No permite que el nombre sea pequeño
                if (nombrePasajero.Length < 3)
                {
                    DialogHelper.MostrarAdvertencia(
                        "El nombre del pasajero debe tener al menos 3 caracteres.",
                        "Nombre Inválido"
                    );
                    TxtNombrePasajero.Focus();
                    return;
                }

                // Realizar la reserva a través del servicio
                var resultado = _reservaService.RealizarReserva(_asientoSeleccionado, nombrePasajero);

                if (resultado.Exitoso)
                {
                    DialogHelper.MostrarExito(resultado.Mensaje, "Reserva Exitosa");

                    // Limpiar selección
                    _asientoSeleccionado = null;
                    TxtNombrePasajero.Text = string.Empty;

                    ActualizarInterfaz();
                }
                else
                {
                    DialogHelper.MostrarError(resultado.Mensaje, "Error en la Reserva");
                }
            }
            catch (Exception ex)
            {
                DialogHelper.MostrarError(
                    $"Error al realizar la reserva: {ex.Message}",
                    "Error Inesperado"
                );
            }
        }

  
        private void CancelarReserva(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_asientoSeleccionado == null || !_asientoSeleccionado.EstaReservado)
                {
                    DialogHelper.MostrarAdvertencia(
                        "Selecciona un asiento reservado para cancelar.",
                        "Asiento No Reservado"
                    );
                    return;
                }

                // Solicitar confirmación
                bool confirmar = DialogHelper.MostrarConfirmacion(
                    $"¿Estás seguro de cancelar la reserva del asiento {_asientoSeleccionado.Numero}?\n\n" +
                    $"Pasajero: {_asientoSeleccionado.NombrePasajero}\n\n" +
                    "Esta acción no se puede deshacer.",
                    "Confirmar Cancelación"
                );

                if (confirmar)
                {
                    var resultado = _reservaService.CancelarReserva(_asientoSeleccionado);

                    if (resultado.Exitoso)
                    {
                        DialogHelper.MostrarInformacion(
                            "La reserva ha sido cancelada exitosamente.",
                            "Cancelación Exitosa"
                        );

                        _asientoSeleccionado = null;
                        TxtNombrePasajero.Text = string.Empty;

                        ActualizarInterfaz();
                    }
                    else
                    {
                        DialogHelper.MostrarError(resultado.Mensaje, "Error al Cancelar");
                    }
                }
            }
            catch (Exception ex)
            {
                DialogHelper.MostrarError(
                    $"Error al cancelar la reserva: {ex.Message}",
                    "Error Inesperado"
                );
            }
        }

        private void ReiniciarSistema(object sender, RoutedEventArgs e)
        {
            try
            {
                //verificar si hay reservas activas
                var estadisticas = _reservaService.ObtenerEstadisticas();

                if (estadisticas.AsientosReservados == 0)
                {
                    DialogHelper.MostrarInformacion(
                        "No hay reservas activas para reiniciar.",
                        "Sistema Vacío"
                    );
                    return;
                }

                //Solicitar confirmación con advertencia
                bool confirmar = DialogHelper.MostrarConfirmacionAdvertencia(
                    $"⚠️ ¿Estás seguro de reiniciar el sistema?\n\n" +
                    $"Se cancelarán {estadisticas.AsientosReservados} reserva(s) activa(s).\n\n" +
                    "Esta acción NO se puede deshacer.",
                    "Confirmar Reinicio del Sistema"
                );

                if (confirmar)
                {
                    _reservaService.ReiniciarSistema();

                    _asientoSeleccionado = null;
                    TxtNombrePasajero.Text = string.Empty;

                    DialogHelper.MostrarInformacion(
                        "🔄 El sistema ha sido reiniciado exitosamente.\n\n" +
                        "Todos los asientos están disponibles nuevamente.",
                        "Sistema Reiniciado"
                    );

                    ActualizarInterfaz();
                }
            }
            catch (Exception ex)
            {
                DialogHelper.MostrarError(
                    $"Error al reiniciar el sistema: {ex.Message}",
                    "Error Inesperado"
                );
            }
        }


        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            try
            {
                var estadisticas = _reservaService.ObtenerEstadisticas();

                if (estadisticas.AsientosReservados > 0)
                {
                    bool confirmar = DialogHelper.MostrarConfirmacion(
                        $"Hay {estadisticas.AsientosReservados} reserva(s) activa(s).\n\n" +
                        "¿Estás seguro de cerrar la aplicación?",
                        "Confirmar Salida"
                    );

                    if (!confirmar)
                    {
                        e.Cancel = true;
                    }
                }
            }
            catch
            {
                
            }

            base.OnClosing(e);
        }
    }
}