using SGH_Hotel.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SGH_Hotel.Models
{
    public class Reserva
    {
        public int IdReserva { get; set; }

        public int IdCliente { get; set; }

        public int IdQuarto { get; set; }

        public DateTime DataEntrada { get; set; }

        public DateTime DataSaida { get; set; }

        public EstadoReserva Estado { get; set; }

        public Reserva()
        {

        }
    }
}
