using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

namespace SGH_Hotel.Repositories
{
    public static class ConexaoBD
    {
        private static readonly string connectionString =
            @"Server=DESKTOP-NDEKA;
              Database=SGHHotel;
              Trusted_Connection=True;
              TrustServerCertificate=True;";

        public static SqlConnection ObterConexao()
        {
            return new SqlConnection(connectionString);
        }
    }
}
