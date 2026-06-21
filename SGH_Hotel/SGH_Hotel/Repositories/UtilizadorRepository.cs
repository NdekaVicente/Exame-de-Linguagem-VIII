using Microsoft.Data.SqlClient;
using SGH_Hotel.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SGH_Hotel.Repositories
{
    public class UtilizadorRepository
    {
        public Utilizador Login(string utilizador, string senha)
        {
            using SqlConnection con = ConexaoBD.ObterConexao();

            string sql = @"SELECT * FROM Utilizadores
                           WHERE Utilizador=@Utilizador
                           AND PalavraPasse=@Senha";

            SqlCommand cmd = new(sql, con);

            cmd.Parameters.AddWithValue("@Utilizador", utilizador);
            cmd.Parameters.AddWithValue("@Senha", senha);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                return new Utilizador
                {
                    IdUtilizador = Convert.ToInt32(dr["IdUtilizador"]),
                    Nome = dr["Nome"].ToString(),
                    UtilizadorLogin = dr["Utilizador"].ToString(),
                    PalavraPasse = dr["PalavraPasse"].ToString(),
                    Perfil = dr["Perfil"].ToString()
                };
            }

            return null;
        }
        public List<Utilizador> ListarTodos()
        {
            List<Utilizador> lista = new();

            using SqlConnection con = ConexaoBD.ObterConexao();

            string sql = "SELECT * FROM Utilizadores";

            SqlCommand cmd = new(sql, con);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                lista.Add(new Utilizador
                {
                    IdUtilizador = Convert.ToInt32(dr["IdUtilizador"]),
                    Nome = dr["Nome"].ToString(),
                    UtilizadorLogin = dr["Utilizador"].ToString(),
                    PalavraPasse = dr["PalavraPasse"].ToString(),
                    Perfil = dr["Perfil"].ToString()
                });
            }

            return lista;
        }
        public void Inserir(Utilizador utilizador)
        {
            using SqlConnection con = ConexaoBD.ObterConexao();

            string sql = @"INSERT INTO Utilizadores
                  (Nome,Utilizador,PalavraPasse,Perfil)
                  VALUES
                  (@Nome,@Utilizador,@Senha,@Perfil)";

            SqlCommand cmd = new(sql, con);

            cmd.Parameters.AddWithValue("@Nome", utilizador.Nome);
            cmd.Parameters.AddWithValue("@Utilizador", utilizador.UtilizadorLogin);
            cmd.Parameters.AddWithValue("@Senha", utilizador.PalavraPasse);
            cmd.Parameters.AddWithValue("@Perfil", utilizador.Perfil);

            con.Open();

            cmd.ExecuteNonQuery();
        }
        public void Actualizar(Utilizador utilizador)
        {
            using SqlConnection con = ConexaoBD.ObterConexao();

            string sql = @"UPDATE Utilizadores SET
                   Nome=@Nome,
                   Utilizador=@Utilizador,
                   PalavraPasse=@Senha,
                   Perfil=@Perfil
                   WHERE IdUtilizador=@Id";

            SqlCommand cmd = new(sql, con);

            cmd.Parameters.AddWithValue("@Id", utilizador.IdUtilizador);
            cmd.Parameters.AddWithValue("@Nome", utilizador.Nome);
            cmd.Parameters.AddWithValue("@Utilizador", utilizador.UtilizadorLogin);
            cmd.Parameters.AddWithValue("@Senha", utilizador.PalavraPasse);
            cmd.Parameters.AddWithValue("@Perfil", utilizador.Perfil);

            con.Open();

            cmd.ExecuteNonQuery();
        }
        public void Eliminar(int id)
        {
            using SqlConnection con = ConexaoBD.ObterConexao();

            SqlCommand cmd = new(
                "DELETE FROM Utilizadores WHERE IdUtilizador=@Id",
                con);

            cmd.Parameters.AddWithValue("@Id", id);

            con.Open();

            cmd.ExecuteNonQuery();
        }
    }
}
