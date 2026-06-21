using Microsoft.Data.SqlClient;
using SGH_Hotel.Enums;
using SGH_Hotel.Models;
using System;
using System.Collections.Generic;

namespace SGH_Hotel.Repositories
{
    public class QuartoRepository
    {
        // =========================
        // LISTAR TODOS
        // =========================
        public List<Quarto> ListarTodos()
        {
            List<Quarto> lista = new();

            using SqlConnection con = ConexaoBD.ObterConexao();

            string sql = "SELECT * FROM Quartos";

            SqlCommand cmd = new(sql, con);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                lista.Add(new Quarto
                {
                    IdQuarto = Convert.ToInt32(dr["IdQuarto"]),
                    Numero = Convert.ToInt32(dr["Numero"]),
                    Tipo = Enum.Parse<TipoQuarto>(dr["Tipo"].ToString()),
                    Capacidade = Convert.ToInt32(dr["Capacidade"]),
                    Comodidades = dr["Comodidades"].ToString(),
                    PrecoNoite = Convert.ToDecimal(dr["PrecoNoite"]),
                    Andar = Convert.ToInt32(dr["Andar"]),
                    Disponivel = Convert.ToBoolean(dr["Disponivel"])
                });
            }

            return lista;
        }

        // =========================
        // INSERIR
        // =========================
        public void Inserir(Quarto quarto)
        {
            using SqlConnection con = ConexaoBD.ObterConexao();

            string sql = @"
            INSERT INTO Quartos
            (
                Numero,
                Tipo,
                Capacidade,
                Comodidades,
                PrecoNoite,
                Andar,
                Disponivel
            )
            VALUES
            (
                @Numero,
                @Tipo,
                @Capacidade,
                @Comodidades,
                @PrecoNoite,
                @Andar,
                @Disponivel
            )";

            SqlCommand cmd = new(sql, con);

            cmd.Parameters.AddWithValue("@Numero", quarto.Numero);
            cmd.Parameters.AddWithValue("@Tipo", quarto.Tipo.ToString());
            cmd.Parameters.AddWithValue("@Capacidade", quarto.Capacidade);
            cmd.Parameters.AddWithValue("@Comodidades", quarto.Comodidades);
            cmd.Parameters.AddWithValue("@PrecoNoite", quarto.PrecoNoite);
            cmd.Parameters.AddWithValue("@Andar", quarto.Andar);
            cmd.Parameters.AddWithValue("@Disponivel", quarto.Disponivel);

            con.Open();

            cmd.ExecuteNonQuery();
        }

        // =========================
        // ACTUALIZAR
        // =========================
        public void Actualizar(Quarto quarto)
        {
            using SqlConnection con = ConexaoBD.ObterConexao();

            string sql = @"
            UPDATE Quartos
            SET
                Numero=@Numero,
                Tipo=@Tipo,
                Capacidade=@Capacidade,
                Comodidades=@Comodidades,
                PrecoNoite=@PrecoNoite,
                Andar=@Andar,
                Disponivel=@Disponivel
            WHERE IdQuarto=@IdQuarto";

            SqlCommand cmd = new(sql, con);

            cmd.Parameters.AddWithValue("@IdQuarto", quarto.IdQuarto);
            cmd.Parameters.AddWithValue("@Numero", quarto.Numero);
            cmd.Parameters.AddWithValue("@Tipo", quarto.Tipo.ToString());
            cmd.Parameters.AddWithValue("@Capacidade", quarto.Capacidade);
            cmd.Parameters.AddWithValue("@Comodidades", quarto.Comodidades);
            cmd.Parameters.AddWithValue("@PrecoNoite", quarto.PrecoNoite);
            cmd.Parameters.AddWithValue("@Andar", quarto.Andar);
            cmd.Parameters.AddWithValue("@Disponivel", quarto.Disponivel);

            con.Open();

            cmd.ExecuteNonQuery();
        }

        // =========================
        // ELIMINAR
        // =========================
        public void Eliminar(int id)
        {
            using SqlConnection con = ConexaoBD.ObterConexao();

            string sql =
                "DELETE FROM Quartos WHERE IdQuarto=@Id";

            SqlCommand cmd = new(sql, con);

            cmd.Parameters.AddWithValue("@Id", id);

            con.Open();

            cmd.ExecuteNonQuery();
        }

        // =========================
        // TOTAL QUARTOS
        // =========================
        public int TotalQuartos()
        {
            using SqlConnection con = ConexaoBD.ObterConexao();

            SqlCommand cmd =
                new("SELECT COUNT(*) FROM Quartos", con);

            con.Open();

            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        // =========================
        // QUARTOS DISPONIVEIS
        // =========================
        public int QuartosDisponiveis()
        {
            using SqlConnection con = ConexaoBD.ObterConexao();

            SqlCommand cmd =
                new("SELECT COUNT(*) FROM Quartos WHERE Disponivel=1", con);

            con.Open();

            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        // =========================
        // OBTER POR ID
        // =========================
        public Quarto ObterPorId(int id)
        {
            using SqlConnection con = ConexaoBD.ObterConexao();

            string sql =
                "SELECT * FROM Quartos WHERE IdQuarto=@Id";

            SqlCommand cmd = new(sql, con);

            cmd.Parameters.AddWithValue("@Id", id);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                return new Quarto
                {
                    IdQuarto = Convert.ToInt32(dr["IdQuarto"]),
                    Numero = Convert.ToInt32(dr["Numero"]),
                    Tipo = Enum.Parse<TipoQuarto>(dr["Tipo"].ToString()),
                    Capacidade = Convert.ToInt32(dr["Capacidade"]),
                    Comodidades = dr["Comodidades"].ToString(),
                    PrecoNoite = Convert.ToDecimal(dr["PrecoNoite"]),
                    Andar = Convert.ToInt32(dr["Andar"]),
                    Disponivel = Convert.ToBoolean(dr["Disponivel"])
                };
            }

            return null;
        }

        // =========================
        // ALTERAR DISPONIBILIDADE
        // =========================
        public void AlterarDisponibilidade(
            int idQuarto,
            bool disponivel)
        {
            using SqlConnection con = ConexaoBD.ObterConexao();

            string sql = @"
            UPDATE Quartos
            SET Disponivel=@Disponivel
            WHERE IdQuarto=@Id";

            SqlCommand cmd = new(sql, con);

            cmd.Parameters.AddWithValue("@Disponivel", disponivel);
            cmd.Parameters.AddWithValue("@Id", idQuarto);

            con.Open();

            cmd.ExecuteNonQuery();
        }

        // =========================
        // DISPONIBILIDADE POR PERIODO
        // =========================
        public List<Quarto> ListarDisponiveisPorPeriodo(
            DateTime entrada,
            DateTime saida)
        {
            List<Quarto> lista = new();

            using SqlConnection con = ConexaoBD.ObterConexao();

            string sql = @"
            SELECT *
            FROM Quartos
            WHERE Disponivel = 1
            AND IdQuarto NOT IN
            (
                SELECT IdQuarto
                FROM Reservas
                WHERE Estado <> 'Cancelada'
                AND
                (
                    DataEntrada <= @Saida
                    AND
                    DataSaida >= @Entrada
                )
            )";

            SqlCommand cmd = new(sql, con);

            cmd.Parameters.AddWithValue("@Entrada", entrada);
            cmd.Parameters.AddWithValue("@Saida", saida);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                lista.Add(new Quarto
                {
                    IdQuarto = Convert.ToInt32(dr["IdQuarto"]),
                    Numero = Convert.ToInt32(dr["Numero"]),
                    Tipo = Enum.Parse<TipoQuarto>(dr["Tipo"].ToString()),
                    Capacidade = Convert.ToInt32(dr["Capacidade"]),
                    Comodidades = dr["Comodidades"].ToString(),
                    PrecoNoite = Convert.ToDecimal(dr["PrecoNoite"]),
                    Andar = Convert.ToInt32(dr["Andar"]),
                    Disponivel = Convert.ToBoolean(dr["Disponivel"])
                });
            }

            return lista;
        }
        public List<Quarto> ListarDisponiveis()
        {
            List<Quarto> lista = new();

            using SqlConnection con = ConexaoBD.ObterConexao();

            string sql = @"
    SELECT *
    FROM Quartos
    WHERE Disponivel = 1";

            SqlCommand cmd = new(sql, con);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                lista.Add(new Quarto
                {
                    IdQuarto = Convert.ToInt32(dr["IdQuarto"]),
                    Numero = Convert.ToInt32(dr["Numero"]),
                    Tipo = Enum.Parse<TipoQuarto>(dr["Tipo"].ToString()),
                    Capacidade = Convert.ToInt32(dr["Capacidade"]),
                    Comodidades = dr["Comodidades"].ToString(),
                    PrecoNoite = Convert.ToDecimal(dr["PrecoNoite"]),
                    Andar = Convert.ToInt32(dr["Andar"]),
                    Disponivel = Convert.ToBoolean(dr["Disponivel"])
                });
            }

            return lista;
        }
        public List<Quarto> ListarIndisponiveis()
        {
            List<Quarto> lista = new();

            using SqlConnection con = ConexaoBD.ObterConexao();

            string sql = @"
    SELECT *
    FROM Quartos
    WHERE Disponivel = 0";

            SqlCommand cmd = new(sql, con);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                lista.Add(new Quarto
                {
                    IdQuarto = Convert.ToInt32(dr["IdQuarto"]),
                    Numero = Convert.ToInt32(dr["Numero"]),
                    Tipo = Enum.Parse<TipoQuarto>(dr["Tipo"].ToString()),
                    Capacidade = Convert.ToInt32(dr["Capacidade"]),
                    Comodidades = dr["Comodidades"].ToString(),
                    PrecoNoite = Convert.ToDecimal(dr["PrecoNoite"]),
                    Andar = Convert.ToInt32(dr["Andar"]),
                    Disponivel = Convert.ToBoolean(dr["Disponivel"])
                });
            }

            return lista;
        }
        

    }
}