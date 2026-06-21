using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;
using SGH_Hotel.Models;

namespace SGH_Hotel.Repositories
{
    public class EstadiaRepository
    {
        public void Inserir(Estadia estadia)
        {
            using SqlConnection con = ConexaoBD.ObterConexao();

            string sql = @"INSERT INTO Estadias
                          (IdReserva, DataCheckIn)
                          VALUES
                          (@IdReserva, @DataCheckIn)";

            SqlCommand cmd = new(sql, con);

            cmd.Parameters.AddWithValue("@IdReserva", estadia.IdReserva);
            cmd.Parameters.AddWithValue("@DataCheckIn", estadia.DataCheckIn);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        public List<Estadia> ListarTodas()
        {
            List<Estadia> lista = new();

            using SqlConnection con = ConexaoBD.ObterConexao();

            string sql = "SELECT * FROM Estadias";

            SqlCommand cmd = new(sql, con);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                lista.Add(new Estadia
                {
                    IdEstadia = Convert.ToInt32(dr["IdEstadia"]),
                    IdReserva = Convert.ToInt32(dr["IdReserva"]),
                    DataCheckIn = Convert.ToDateTime(dr["DataCheckIn"]),
                    DataCheckOut = dr["DataCheckOut"] == DBNull.Value
                        ? null
                        : Convert.ToDateTime(dr["DataCheckOut"])
                });
            }

            return lista;
        }
        public class FacturaRepository
        {
            public void Inserir(Factura factura)
            {
                using SqlConnection con = ConexaoBD.ObterConexao();

                string sql = @"INSERT INTO Facturas
                         (
                            IdEstadia,
                            TotalNoites,
                            TotalServicos,
                            IVA,
                            TotalPagar,
                            DataEmissao
                         )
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
                cmd.ExecuteNonQuery();
            }
        }
        public Estadia ObterPorId(int idEstadia)
        {
            using SqlConnection con = ConexaoBD.ObterConexao();

            string sql = "SELECT * FROM Estadias WHERE IdEstadia=@IdEstadia";

            SqlCommand cmd = new(sql, con);

            cmd.Parameters.AddWithValue("@IdEstadia", idEstadia);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                return new Estadia
                {
                    IdEstadia = Convert.ToInt32(dr["IdEstadia"]),
                    IdReserva = Convert.ToInt32(dr["IdReserva"]),
                    DataCheckIn = Convert.ToDateTime(dr["DataCheckIn"]),
                    DataCheckOut = dr["DataCheckOut"] == DBNull.Value
                        ? null
                        : Convert.ToDateTime(dr["DataCheckOut"])
                };
            }

            return null;
        }
        public void RegistarCheckOut(int idEstadia)
        {
            using SqlConnection con = ConexaoBD.ObterConexao();

            string sql = @"UPDATE Estadias
                   SET DataCheckOut = @DataCheckOut
                   WHERE IdEstadia = @IdEstadia";

            SqlCommand cmd = new SqlCommand(sql, con);

            cmd.Parameters.AddWithValue("@IdEstadia", idEstadia);
            cmd.Parameters.AddWithValue("@DataCheckOut", DateTime.Now);

            con.Open();
            cmd.ExecuteNonQuery();
        }


    }
}

