using System;
using System.Collections.Generic;
using System.Text;
using SGH_Hotel.Interfaces;


namespace SGH_Hotel.Models
{
    public class Factura : IFacturavel
    {
        public int IdFactura { get; set; }

        public int IdEstadia { get; set; }

        public decimal TotalNoites { get; set; }

        public decimal TotalServicos { get; set; }

        public decimal IVA { get; set; }

        public decimal TotalPagar { get; set; }

        public DateTime DataEmissao { get; set; }

        public decimal CalcularTotal()
        {
            TotalPagar = TotalNoites + TotalServicos + IVA;
            return TotalPagar;
        }
    }
}
