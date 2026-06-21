using System;
using System.Collections.Generic;
using System.Text;

namespace SGH_Hotel.Utils
{
    public static class Formatador
    {
        public static string Dinheiro(decimal valor)
        {
            return valor.ToString("N2") + " Kz";
        }

        public static string Data(DateTime data)
        {
            return data.ToString("dd/MM/yyyy");
        }

        public static string DataHora(DateTime data)
        {
            return data.ToString("dd/MM/yyyy HH:mm");
        }
    }
}
