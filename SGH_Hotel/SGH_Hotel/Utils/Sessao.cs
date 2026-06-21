using System;
using System.Collections.Generic;
using System.Text;

namespace SGH_Hotel.Utils
{
    public static class Sessao
    {
        public static int IdUtilizador { get; set; }

        public static string Nome { get; set; }

        public static string Perfil { get; set; }

        public static bool UtilizadorAutenticado =>
            IdUtilizador > 0;

        public static void TerminarSessao()
        {
            IdUtilizador = 0;
            Nome = string.Empty;
            Perfil = string.Empty;
        }
    }
}
