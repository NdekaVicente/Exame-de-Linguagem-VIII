using System;
using System.Collections.Generic;
using System.Text;


namespace SGH_Hotel.Models
{
    public class Estadia
    {
        public int IdEstadia { get; set; }

        public int IdReserva { get; set; }

        public DateTime DataCheckIn { get; set; }

        public DateTime? DataCheckOut { get; set; }

        public List<ItemServico> Servicos { get; set; }

        public Estadia()
        {
            Servicos = new List<ItemServico>();
        }
    }   
}