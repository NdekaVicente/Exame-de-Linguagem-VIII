using System;
using System.Collections.Generic;
using System.Text;

namespace SGH_Hotel.Exceptions
{
    public class ReservaNaoEncontradaException : Exception
    {
        public ReservaNaoEncontradaException()
            : base("Reserva não encontrada.")
        {
        }
    }
}
