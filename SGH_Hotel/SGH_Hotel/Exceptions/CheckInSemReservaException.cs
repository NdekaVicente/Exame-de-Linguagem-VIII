using System;
using System.Collections.Generic;
using System.Text;

namespace SGH_Hotel.Exceptions
{
    public class CheckInSemReservaException : Exception
    {
        public CheckInSemReservaException()
            : base("Não existe reserva para realizar check-in.")
        {
        }
    }
}
