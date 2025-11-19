using System;
using System.Collections.Generic;
using System.Data;
using Npgsql;
using FarmaciaApp.Modelos;

namespace FarmaciaApp.Datos
{
    public class MedicamentoDAL
    {
        public List<Medicamento> Listar()
        {
            var lista = new List<Medicamento>();

            using (var cnn = DbConexion.GetConnection())
            {
                cnn.Open();
                using (var cmd = new NpgsqlCommand())
                {
                    cmd.Connection = cnn;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT * FROM fn_listar_medicamentos();";

                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            var m = new Medicamento
                            {
                                IdMedicamento = dr.GetInt32(0),
                                Nombre = dr.GetString(1),
                                Imagen = dr.IsDBNull(2) ? "" : dr.GetString(2),
                                Cantidad = dr.GetInt32(3),
                                Precio = dr.GetDecimal(4)
                            };
                            lista.Add(m);
                        }
                    }
                }
            }
            return lista;
        }

        public void Agregar(Medicamento m)
        {
            using (var cnn = DbConexion.GetConnection())
            {
                cnn.Open();
                using (var cmd = new NpgsqlCommand())
                {
                    cmd.Connection = cnn;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "CALL sp_agregar_medicamento(@p_nombre, @p_imagen, @p_cantidad, @p_precio);";
                    cmd.Parameters.AddWithValue("p_nombre", m.Nombre);
                    cmd.Parameters.AddWithValue("p_imagen", (object)m.Imagen ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("p_cantidad", m.Cantidad);
                    cmd.Parameters.AddWithValue("p_precio", m.Precio);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Modificar(Medicamento m)
        {
            using (var cnn = DbConexion.GetConnection())
            {
                cnn.Open();
                using (var cmd = new NpgsqlCommand())
                {
                    cmd.Connection = cnn;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "CALL sp_modificar_medicamento(@p_id, @p_nombre, @p_imagen, @p_cantidad, @p_precio);";
                    cmd.Parameters.AddWithValue("p_id", m.IdMedicamento);
                    cmd.Parameters.AddWithValue("p_nombre", m.Nombre);
                    cmd.Parameters.AddWithValue("p_imagen", (object)m.Imagen ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("p_cantidad", m.Cantidad);
                    cmd.Parameters.AddWithValue("p_precio", m.Precio);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Eliminar(int id)
        {
            using (var cnn = DbConexion.GetConnection())
            {
                cnn.Open();
                using (var cmd = new NpgsqlCommand())
                {
                    cmd.Connection = cnn;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "CALL sp_eliminar_medicamento(@p_id);";
                    cmd.Parameters.AddWithValue("p_id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Reabastecer(int id, int cantidadExtra)
        {
            using (var cnn = DbConexion.GetConnection())
            {
                cnn.Open();
                using (var cmd = new NpgsqlCommand())
                {
                    cmd.Connection = cnn;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "CALL sp_reabastecer_medicamento(@p_id, @p_cantidad);";
                    cmd.Parameters.AddWithValue("p_id", id);
                    cmd.Parameters.AddWithValue("p_cantidad", cantidadExtra);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
