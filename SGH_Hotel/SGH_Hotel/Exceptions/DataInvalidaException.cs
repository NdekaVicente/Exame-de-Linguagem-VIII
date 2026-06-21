using System;
using System.Collections.Generic;
using System.Text;

namespace SGH_Hotel.Exceptions
{
    public class DataInvalidaException : Exception
    {
        public DataInvalidaException()
            : base("Datas inválidas.")
        {
        }
    }
}
