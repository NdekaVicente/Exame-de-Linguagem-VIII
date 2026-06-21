using Microsoft.Data.SqlClient;
using SGH_Hotel.Enums;
using SGH_Hotel.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;


namespace SGH_Hotel.Repositories
{
   
        public class ReservaRepository
        {
            public void Inserir(Reserva reserva)
            {
                using (SqlConnection con = ConexaoBD.ObterConexao())
                {
                    string sql = @"INSERT INTO Reservas
                              (IdCliente, IdQuarto, DataEntrada, DataSaida, Estado)
                               VALUES
                              (@IdCliente, @IdQuarto, @DataEntrada, @DataSaida, @Estado)";

                    SqlCommand cmd = new SqlCommand(sql, con);

                    cmd.Parameters.AddWithValue("@IdCliente", reserva.IdCliente);
                    cmd.Parameters.AddWithValue("@IdQuarto", reserva.IdQuarto);
                    cmd.Parameters.AddWithValue("@DataEntrada", reserva.DataEntrada);
                    cmd.Parameters.AddWithValue("@DataSaida", reserva.DataSaida);
                    cmd.Parameters.AddWithValue("@Estado", reserva.Estado.ToString());

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        //método ListarTodos()
        public List<Reserva> ListarTodos()
        {
            List<Reserva> lista = new();

            using SqlConnection con = ConexaoBD.ObterConexao();

            string sql = "SELECT * FROM Reservas";

            SqlCommand cmd = new(sql, con);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Reserva reserva = new()
                {
                    IdReserva = Convert.ToInt32(dr["IdReserva"]),
                    IdCliente = Convert.ToInt32(dr["IdCliente"]),
                    IdQuarto = Convert.ToInt32(dr["IdQuarto"]),
                    DataEntrada = Convert.ToDateTime(dr["DataEntrada"]),
                    DataSaida = Convert.ToDateTime(dr["DataSaida"]),
                    Estado = Enum.Parse<EstadoReserva>(
                        dr["Estado"].ToString())
                };

                lista.Add(reserva);
            }

            return lista;
        }
        //Verificar Disponibilidade
        public bool VerificarDisponibilidade(
        int idQuarto,
        DateTime entrada,
        DateTime saida)
        {
            using SqlConnection con = ConexaoBD.ObterConexao();

            string sql =
            @"SELECT COUNT(*) FROM Reservas
      WHERE IdQuarto=@IdQuarto
      AND Estado <> 'Cancelada'
      AND
      (
         @Entrada < DataSaida
         AND
         @Saida > DataEntrada
      )";

            SqlCommand cmd = new(sql, con);

            cmd.Parameters.AddWithValue("@IdQuarto", idQuarto);
            cmd.Parameters.AddWithValue("@Entrada", entrada);
            cmd.Parameters.AddWithValue("@Saida", saida);

            con.Open();

            int total = (int)cmd.ExecuteScalar();

            return total == 0;
        }
        //método Actualizar()
        public void Actualizar(Reserva reserva)
        {
            using SqlConnection con = ConexaoBD.ObterConexao();

            string sql = @"UPDATE Reservas SET
                  IdCliente=@IdCliente,
                  IdQuarto=@IdQuarto,
                  DataEntrada=@DataEntrada,
                  DataSaida=@DataSaida,
                  Estado=@Estado
                  WHERE IdReserva=@IdReserva";

            SqlCommand cmd = new(sql, con);

            cmd.Parameters.AddWithValue("@IdReserva", reserva.IdReserva);
            cmd.Parameters.AddWithValue("@IdCliente", reserva.IdCliente);
            cmd.Parameters.AddWithValue("@IdQuarto", reserva.IdQuarto);
            cmd.Parameters.AddWithValue("@DataEntrada", reserva.DataEntrada);
            cmd.Parameters.AddWithValue("@DataSaida", reserva.DataSaida);
            cmd.Parameters.AddWithValue("@Estado", reserva.Estado.ToString());

            con.Open();
            cmd.ExecuteNonQuery();
        }
        //CancelarReserva()
        public void CancelarReserva(int idReserva)
        {
            using SqlConnection con = ConexaoBD.ObterConexao();

            string sql = @"UPDATE Reservas
                   SET Estado='Cancelada'
                   WHERE IdReserva=@IdReserva";

            SqlCommand cmd = new(sql, con);

            cmd.Parameters.AddWithValue("@IdReserva", idReserva);

            con.Open();
            cmd.ExecuteNonQuery();
        }
        public Reserva ObterPorId(int idReserva)
        {
            using SqlConnection con = ConexaoBD.ObterConexao();

            string sql = "SELECT * FROM Reservas WHERE IdReserva=@IdReserva";

            SqlCommand cmd = new(sql, con);

            cmd.Parameters.AddWithValue("@IdReserva", idReserva);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                return new Reserva
                {
                    IdReserva = Convert.ToInt32(dr["IdReserva"]),
                    IdCliente = Convert.ToInt32(dr["IdCliente"]),
                    IdQuarto = Convert.ToInt32(dr["IdQuarto"]),
                    DataEntrada = Convert.ToDateTime(dr["DataEntrada"]),
                    DataSaida = Convert.ToDateTime(dr["DataSaida"]),
                    Estado = Enum.Parse<EstadoReserva>(
                        dr["Estado"].ToString())
                };
            }

            return null;
        }
        public DataTable HistoricoPorCliente(int idCliente)
        {
            using SqlConnection con = ConexaoBD.ObterConexao();

            string sql = @"
    SELECT
        r.IdReserva,
        q.Numero,
        q.Tipo,
        r.DataEntrada,
        r.DataSaida,
        r.Estado
    FROM Reservas r
    INNER JOIN Quartos q
        ON r.IdQuarto = q.IdQuarto
    WHERE r.IdCliente = @IdCliente";

            SqlCommand cmd = new(sql, con);

            cmd.Parameters.AddWithValue("@IdCliente", idCliente);

            SqlDataAdapter da = new(cmd);

            DataTable dt = new();

            da.Fill(dt);

            return dt;
        }
        public DataTable RelatorioOcupacao(DateTime inicio, DateTime fim)
        {
            using SqlConnection con = ConexaoBD.ObterConexao();

            string sql = @"
    SELECT
        r.IdReserva,
        c.Nome AS Cliente,
        q.Numero AS Quarto,
        q.Tipo,
        r.DataEntrada,
        r.DataSaida,
        r.Estado
    FROM Reservas r
    INNER JOIN Clientes c
        ON r.IdCliente = c.IdCliente
    INNER JOIN Quartos q
        ON r.IdQuarto = q.IdQuarto
    WHERE
        r.Estado <> 'Cancelada'
        AND r.DataEntrada <= @Fim
        AND r.DataSaida >= @Inicio
    ORDER BY r.DataEntrada";

            SqlCommand cmd = new SqlCommand(sql, con);

            cmd.Parameters.AddWithValue("@Inicio", inicio);
            cmd.Parameters.AddWithValue("@Fim", fim);

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable tabela = new DataTable();

            da.Fill(tabela);

            return tabela;
        }
        public int TotalReservasActivas()
        {
            using SqlConnection con = ConexaoBD.ObterConexao();

            SqlCommand cmd = new(
                "SELECT COUNT(*) FROM Reservas WHERE Estado='Activa'", con);

            con.Open();

            return (int)cmd.ExecuteScalar();
        }
        public void IniciarReserva(int idReserva)
        {
            using SqlConnection con = ConexaoBD.ObterConexao();

            string sql =
            @"UPDATE Reservas
      SET Estado='EmCurso'
      WHERE IdReserva=@IdReserva";

            SqlCommand cmd = new(sql, con);

            cmd.Parameters.AddWithValue("@IdReserva", idReserva);

            con.Open();

            cmd.ExecuteNonQuery();
        }

        public void FinalizarReserva(int idReserva)
        {
            using SqlConnection con = ConexaoBD.ObterConexao();

            string sql =
            @"UPDATE Reservas
      SET Estado='Finalizada'
      WHERE IdReserva=@IdReserva";

            SqlCommand cmd = new(sql, con);

            cmd.Parameters.AddWithValue("@IdReserva", idReserva);

            con.Open();

            cmd.ExecuteNonQuery();
        }
        public DataTable ObterMonitorReservas()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = ConexaoBD.ObterConexao())
            {
                conn.Open();

                string sql = @"
        SELECT
            r.IdReserva,
            c.Nome AS Cliente,
            q.Numero AS Quarto,
            q.Tipo,
            r.DataEntrada,
            r.DataSaida,
            r.Estado
        FROM Reservas r
        INNER JOIN Clientes c
            ON c.IdCliente = r.IdCliente
        INNER JOIN Quartos q
            ON q.IdQuarto = r.IdQuarto
        ORDER BY r.DataEntrada DESC";

                SqlDataAdapter da =
                    new SqlDataAdapter(sql, conn);

                da.Fill(dt);
            }

            return dt;
        }

    }
    }
