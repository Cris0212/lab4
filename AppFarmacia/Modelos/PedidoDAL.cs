using System;
using System.Collections.Generic;
using System.Data;
using Npgsql;
using FarmaciaApp.Modelos;

namespace FarmaciaApp.Datos
{
    public class PedidoDAL
    {
        public void CrearPedido(int idCliente, List<ItemCarrito> items)
        {
            using (var cnn = DbConexion.GetConnection())
            {
                cnn.Open();
                using (var tran = cnn.BeginTransaction())
                {
                    try
                    {
                        decimal total = 0;
                        foreach (var it in items)
                            total += it.Subtotal;

                        int idPedido;
                        using (var cmd = new NpgsqlCommand())
                        {
                            cmd.Connection = cnn;
                            cmd.Transaction = tran;
                            cmd.CommandType = CommandType.Text;
                            cmd.CommandText = "SELECT fn_crear_pedido(@p_id_cliente, @p_total);";
                            cmd.Parameters.AddWithValue("p_id_cliente", idCliente);
                            cmd.Parameters.AddWithValue("p_total", total);

                            object result = cmd.ExecuteScalar();
                            idPedido = (int)result;
                        }

                        foreach (var it in items)
                        {
                            // Agregar detalle
                            using (var cmd = new NpgsqlCommand())
                            {
                                cmd.Connection = cnn;
                                cmd.Transaction = tran;
                                cmd.CommandType = CommandType.Text;
                                cmd.CommandText = "CALL sp_agregar_detalle_pedido(@p_id_pedido, @p_id_medicamento, @p_cantidad, @p_precio_unitario);";
                                cmd.Parameters.AddWithValue("p_id_pedido", idPedido);
                                cmd.Parameters.AddWithValue("p_id_medicamento", it.IdMedicamento);
                                cmd.Parameters.AddWithValue("p_cantidad", it.Cantidad);
                                cmd.Parameters.AddWithValue("p_precio_unitario", it.PrecioUnitario);
                                cmd.ExecuteNonQuery();
                            }

                            // Descontar inventario
                            using (var cmd = new NpgsqlCommand())
                            {
                                cmd.Connection = cnn;
                                cmd.Transaction = tran;
                                cmd.CommandType = CommandType.Text;
                                cmd.CommandText = "CALL sp_descontar_inventario(@p_id_medicamento, @p_cantidad);";
                                cmd.Parameters.AddWithValue("p_id_medicamento", it.IdMedicamento);
                                cmd.Parameters.AddWithValue("p_cantidad", it.Cantidad);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
