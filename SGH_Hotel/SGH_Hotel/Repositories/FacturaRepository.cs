using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;
using SGH_Hotel.Models;

namespace SGH_Hotel.Repositories
{
    public class FacturaRepository
    {
        public int Inserir(Factura factura)
        {
            using SqlConnection con = ConexaoBD.ObterConexao();

            string sql = @"
            INSERT INTO Facturas
            (
                IdEstadia,
                TotalNoites,
                TotalServicos,
                IVA,
                TotalPagar,
                DataEmissao
            )
            OUTPUT INSERTED.IdFactura
            VALUES
            (
                @IdEstadia,
                @TotalNoites,
                @TotalServicos,
                @IVA,
                @TotalPagar,
                @DataEmissao
            )";

            SqlCommand cmd = new(sql, con);

            cmd.Parameters.AddWithValue("@IdEstadia", factura.IdEstadia);
            cmd.Parameters.AddWithValue("@TotalNoites", factura.TotalNoites);
            cmd.Parameters.AddWithValue("@TotalServicos", factura.TotalServicos);
            cmd.Parameters.AddWithValue("@IVA", factura.IVA);
            cmd.Parameters.AddWithValue("@TotalPagar", factura.TotalPagar);
            cmd.Parameters.AddWithValue("@DataEmissao", factura.DataEmissao);

            con.Open();

            return Convert.ToInt32(cmd.ExecuteScalar());
        }
        public decimal ReceitaTotal()
        {
            using SqlConnection con = ConexaoBD.ObterConexao();

            SqlCommand cmd = new(
                "SELECT ISNULL(SUM(TotalPagar),0) FROM Facturas", con);

            con.Open();

            return Convert.ToDecimal(cmd.ExecuteScalar());
        }
    }
}
