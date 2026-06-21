using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace SGH_Hotel.Repositories
{
    public class DashboardRepository
    {
        // Total de quartos
        public int TotalQuartos()
        {
            using SqlConnection con = ConexaoBD.ObterConexao();

            SqlCommand cmd = new(
                "SELECT COUNT(*) FROM Quartos", con);

            con.Open();

            return (int)cmd.ExecuteScalar();
        }

        // Quartos livres
        public int QuartosLivres()
        {
            using SqlConnection con = ConexaoBD.ObterConexao();

            SqlCommand cmd = new(
                "SELECT COUNT(*) FROM Quartos WHERE Disponivel = 1", con);

            con.Open();

            return (int)cmd.ExecuteScalar();
        }

        // Quartos ocupados
        public int QuartosOcupados()
        {
            using SqlConnection con = ConexaoBD.ObterConexao();

            SqlCommand cmd = new(
                "SELECT COUNT(*) FROM Quartos WHERE Disponivel = 0", con);

            con.Open();

            return (int)cmd.ExecuteScalar();
        }

        // Total de clientes
        public int TotalClientes()
        {
            using SqlConnection con = ConexaoBD.ObterConexao();

            SqlCommand cmd = new(
                "SELECT COUNT(*) FROM Clientes", con);

            con.Open();

            return (int)cmd.ExecuteScalar();
        }

        // Reservas confirmadas
        public int TotalReservas()
        {
            using SqlConnection con = ConexaoBD.ObterConexao();

            SqlCommand cmd = new(
                "SELECT COUNT(*) FROM Reservas WHERE Estado='Confirmada'", con);

            con.Open();

            return (int)cmd.ExecuteScalar();
        }

        // Facturação do dia
        public decimal FacturacaoHoje()
        {
            using SqlConnection con = ConexaoBD.ObterConexao();

            SqlCommand cmd = new(
                @"SELECT ISNULL(SUM(TotalPagar),0)
                  FROM Facturas
                  WHERE CAST(DataEmissao AS DATE)=CAST(GETDATE() AS DATE)", con);

            con.Open();

            return Convert.ToDecimal(cmd.ExecuteScalar());
        }
    }
}
