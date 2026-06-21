using Microsoft.Data.SqlClient;
using SGH_Hotel.Models;
using System;
using System.Collections.Generic;
using System.Text;


namespace SGH_Hotel.Repositories
{
    public class ClienteRepository
    {
        public void Inserir(Cliente cliente)
        {
            using SqlConnection con = ConexaoBD.ObterConexao();

            string sql = @"INSERT INTO Clientes
                         (Nome,BI,Telefone,Email,Nacionalidade)
                         VALUES
                         (@Nome,@BI,@Telefone,@Email,@Nacionalidade)";

            SqlCommand cmd = new(sql, con);

            cmd.Parameters.AddWithValue("@Nome", cliente.Nome);
            cmd.Parameters.AddWithValue("@BI", cliente.BI);
            cmd.Parameters.AddWithValue("@Telefone", cliente.Telefone);
            cmd.Parameters.AddWithValue("@Email", cliente.Email);
            cmd.Parameters.AddWithValue("@Nacionalidade", cliente.Nacionalidade);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        public List<Cliente> ListarTodos()
        {
            List<Cliente> lista = new();

            using SqlConnection con = ConexaoBD.ObterConexao();

            string sql = "SELECT * FROM Clientes";

            SqlCommand cmd = new(sql, con);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Cliente cliente = new()
                {
                    IdCliente = Convert.ToInt32(dr["IdCliente"]),
                    Nome = dr["Nome"].ToString(),
                    BI = dr["BI"].ToString(),
                    Telefone = dr["Telefone"].ToString(),
                    Email = dr["Email"].ToString(),
                    Nacionalidade = dr["Nacionalidade"].ToString()
                };

                lista.Add(cliente);
            }

            return lista;
        }

        public void Actualizar(Cliente cliente)
        {
            using SqlConnection con = ConexaoBD.ObterConexao();

            string sql = @"UPDATE Clientes SET
                         Nome=@Nome,
                         BI=@BI,
                         Telefone=@Telefone,
                         Email=@Email,
                         Nacionalidade=@Nacionalidade
                         WHERE IdCliente=@IdCliente";

            SqlCommand cmd = new(sql, con);

            cmd.Parameters.AddWithValue("@IdCliente", cliente.IdCliente);
            cmd.Parameters.AddWithValue("@Nome", cliente.Nome);
            cmd.Parameters.AddWithValue("@BI", cliente.BI);
            cmd.Parameters.AddWithValue("@Telefone", cliente.Telefone);
            cmd.Parameters.AddWithValue("@Email", cliente.Email);
            cmd.Parameters.AddWithValue("@Nacionalidade", cliente.Nacionalidade);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        public void Eliminar(int idCliente)
        {
            using SqlConnection con = ConexaoBD.ObterConexao();

            string sql = "DELETE FROM Clientes WHERE IdCliente=@IdCliente";

            SqlCommand cmd = new(sql, con);

            cmd.Parameters.AddWithValue("@IdCliente", idCliente);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        public Cliente ObterPorId(int idCliente)
        {
            using SqlConnection con = ConexaoBD.ObterConexao();

            string sql = "SELECT * FROM Clientes WHERE IdCliente=@IdCliente";

            SqlCommand cmd = new(sql, con);

            cmd.Parameters.AddWithValue("@IdCliente", idCliente);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                return new Cliente
                {
                    IdCliente = Convert.ToInt32(dr["IdCliente"]),
                    Nome = dr["Nome"].ToString(),
                    BI = dr["BI"].ToString(),
                    Telefone = dr["Telefone"].ToString(),
                    Email = dr["Email"].ToString(),
                    Nacionalidade = dr["Nacionalidade"].ToString()
                };
            }

            return null;
        }

        public int TotalClientes()
        {
            using SqlConnection con = ConexaoBD.ObterConexao();

            SqlCommand cmd = new(
                "SELECT COUNT(*) FROM Clientes", con);

            con.Open();

            return (int)cmd.ExecuteScalar();
        }
    }
}
