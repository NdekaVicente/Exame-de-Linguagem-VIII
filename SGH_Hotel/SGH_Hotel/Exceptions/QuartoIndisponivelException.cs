using System;
using System.Collections.Generic;
using System.Text;

namespace SGH_Hotel.Exceptions
{
    public class QuartoIndisponivelException : Exception
    {
        public QuartoIndisponivelException()
            : base("Quarto indisponível.")
        {
        }
    }
}
