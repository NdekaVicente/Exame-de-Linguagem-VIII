using SGH_Hotel.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SGH_Hotel.Services
{
    public class FacturaService
    {
        private const decimal TAXA_IVA = 0.14m;

        public Factura GerarFactura(
            decimal precoNoite,
            int numeroNoites,
            decimal totalServicos,
            int idEstadia)
        {
            decimal totalNoites = precoNoite * numeroNoites;

            decimal subtotal = totalNoites + totalServicos;

            decimal iva = subtotal * TAXA_IVA;

            Factura factura = new Factura
            {
                IdEstadia = idEstadia,
                TotalNoites = totalNoites,
                TotalServicos = totalServicos,
                IVA = iva,
                DataEmissao = DateTime.Now
            };

            factura.TotalPagar = factura.CalcularTotal();

            return factura;
        }
    }
}
