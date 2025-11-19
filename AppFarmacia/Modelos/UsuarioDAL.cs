using System.Data;
using Npgsql;
using FarmaciaApp.Modelos;

namespace FarmaciaApp.Datos
{
    public class UsuarioDAL
    {
        public Usuario Login(string usuario, string contraseña)
        {
            using (var cnn = DbConexion.GetConnection())
            {
                cnn.Open();
                using (var cmd = new NpgsqlCommand())
                {
                    cmd.Connection = cnn;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT * FROM fn_login(@p_usuario, @p_contra);";
                    cmd.Parameters.AddWithValue("p_usuario", usuario);
                    cmd.Parameters.AddWithValue("p_contra", contraseña);

                    using (var dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            return new Usuario
                            {
                                IdUsuario = dr.GetInt32(0),
                                NombreUsuario = dr.GetString(1),
                                Rol = dr.GetString(2)
                            };
                        }
                    }
                }
            }
            return null;
        }

        public int RegistrarCliente(string usuario, string contraseña)
        {
            using (var cnn = DbConexion.GetConnection())
            {
                cnn.Open();
                using (var cmd = new NpgsqlCommand())
                {
                    cmd.Connection = cnn;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT fn_registrar_cliente(@p_usuario, @p_contra);";
                    cmd.Parameters.AddWithValue("p_usuario", usuario);
                    cmd.Parameters.AddWithValue("p_contra", contraseña);

                    object result = cmd.ExecuteScalar();
                    return result != null ? (int)result : 0;
                }
            }
        }
    }
}
