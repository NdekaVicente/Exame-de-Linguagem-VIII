using Microsoft.Data.SqlClient;
using SGH_Hotel.Models;
using System;
using System.Collections.Generic;
using System.Text;


namespace SGH_Hotel.Repositories
{
    public class ItemServicoRepository
    {
        public void Inserir(int idEstadia, ItemServico servico)
        {
            using SqlConnection con = ConexaoBD.ObterConexao();

            string sql = @"INSERT INTO ItemServicos
                          (IdEstadia,Descricao,Preco)
                          VALUES
                          (@IdEstadia,@Descricao,@Preco)";

            SqlCommand cmd = new(sql, con);

            cmd.Parameters.AddWithValue("@IdEstadia", idEstadia);
            cmd.Parameters.AddWithValue("@Descricao", servico.Descricao);
            cmd.Parameters.AddWithValue("@Preco", servico.Preco);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        public List<ItemServico> ListarPorEstadia(int idEstadia)
        {
            List<ItemServico> lista = new();

            using SqlConnection con = ConexaoBD.ObterConexao();

            string sql = @"SELECT * FROM ItemServicos
                           WHERE IdEstadia=@IdEstadia";

            SqlCommand cmd = new(sql, con);

            cmd.Parameters.AddWithValue("@IdEstadia", idEstadia);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                lista.Add(new ItemServico
                {
                    IdItemServico = Convert.ToInt32(dr["IdItemServico"]),
                    Descricao = dr["Descricao"].ToString(),
                    Preco = Convert.ToDecimal(dr["Preco"])
                });
            }

            return lista;
        }

        public decimal TotalServicos(int idEstadia)
        {
            using SqlConnection con = ConexaoBD.ObterConexao();

            string sql = @"SELECT ISNULL(SUM(Preco),0)
                           FROM ItemServicos
                           WHERE IdEstadia=@IdEstadia";

            SqlCommand cmd = new(sql, con);

            cmd.Parameters.AddWithValue("@IdEstadia", idEstadia);

            con.Open();

            return Convert.ToDecimal(cmd.ExecuteScalar());
        }
    }
}
