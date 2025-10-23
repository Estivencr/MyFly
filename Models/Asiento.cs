using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace MyFly.Models
{
    
    public class Asiento : INotifyPropertyChanged
    {
        private bool _estaReservado;
        private string _nombrePasajero;
        private bool _estaSeleccionado;

        public string Numero { get; set; }
        public bool EspacioDespues { get; set; }

        public bool EstaReservado
        {
            get => _estaReservado;
            set
            {
                if (_estaReservado != value)
                {
                    _estaReservado = value;
                    OnPropertyChanged(nameof(EstaReservado));
                    OnPropertyChanged(nameof(ColorFondo));
                    OnPropertyChanged(nameof(ColorBorde));
                }
            }
        }

        public string NombrePasajero
        {
            get => _nombrePasajero;
            set
            {
                if (_nombrePasajero != value)
                {
                    _nombrePasajero = value;
                    OnPropertyChanged(nameof(NombrePasajero));
                }
            }
        }

        public bool EstaSeleccionado
        {
            get => _estaSeleccionado;
            set
            {
                if (_estaSeleccionado != value)
                {
                    _estaSeleccionado = value;
                    OnPropertyChanged(nameof(EstaSeleccionado));
                    OnPropertyChanged(nameof(ColorFondo));
                    OnPropertyChanged(nameof(ColorBorde));
                }
            }
        }

        public Brush ColorFondo
        {
            get
            {
                if (EstaSeleccionado)
                    return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#3498DB"));
                if (EstaReservado)
                    return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E74C3C"));
                return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#27AE60"));
            }
        }

        public Brush ColorBorde
        {
            get
            {
                if (EstaSeleccionado)
                    return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2980B9"));
                if (EstaReservado)
                    return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#C0392B"));
                return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#229954"));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
