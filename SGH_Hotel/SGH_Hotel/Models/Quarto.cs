using SGH_Hotel.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SGH_Hotel.Models
{
    public class Quarto
    {
        public int IdQuarto { get; set; }

        public int Numero { get; set; }

        public TipoQuarto Tipo { get; set; }

        public int Capacidade { get; set; }

        public string Comodidades { get; set; }

        public decimal PrecoNoite { get; set; }

        public int Andar { get; set; }

        public bool Disponivel { get; set; }
    }
}
