using SGH_Hotel.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SGH_Hotel.Services
{
    public class EstadiaService
    {
        public Estadia RealizarCheckIn(int idReserva)
        {
            Estadia estadia = new Estadia
            {
                IdReserva = idReserva,
                DataCheckIn = DateTime.Now
            };

            return estadia;
        }

        public void RealizarCheckOut(Estadia estadia)
        {
            estadia.DataCheckOut = DateTime.Now;
        }
    }
}