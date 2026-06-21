using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace SGH_Hotel.Utils
{
    public static class Validador
    {
        public static bool CampoVazio(string texto)
        {
            return string.IsNullOrWhiteSpace(texto);
        }

        public static bool EmailValido(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            return Regex.IsMatch(
                email,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        public static bool TelefoneValido(string telefone)
        {
            return telefone.Length >= 9;
        }

        public static bool DatasValidas(
            DateTime entrada,
            DateTime saida)
        {
            return entrada < saida;
        }
    }
}
