using System;
using System.Collections.Generic;
using System.Text;

namespace SGH_Hotel.Models
{
    public class Utilizador
    {
        public int IdUtilizador { get; set; }

        public string Nome { get; set; }

        public string UtilizadorLogin { get; set; }

        public string PalavraPasse { get; set; }

        public string Perfil { get; set; }
    }
}
