using System.Configuration;
using Npgsql;

namespace FarmaciaApp
{
    public static class DbConexion
    {
        public static NpgsqlConnection GetConnection()
        {
            string cadena = ConfigurationManager
                .ConnectionStrings["cnnFarmacia"]
                .ConnectionString;

            return new NpgsqlConnection(cadena);
        }
    }
}
