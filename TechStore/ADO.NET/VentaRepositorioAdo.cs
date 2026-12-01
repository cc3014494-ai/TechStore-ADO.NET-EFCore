
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using TechStore.Modelos;
using TechStore.Interfaces;

namespace TechStore.ADO_NET
{
    public class VentaRepositorioAdo : IVentaRepositorio
    {
        private readonly Conexion conexion = new Conexion();

        public int RegistrarVenta(
            int idCliente,
            List<(int IdProducto, int Cantidad)> items)
        {
            if (items == null || items.Count == 0)
                throw new Exception("La venta debe tener productos.");

            if (items.Exists(x => x.Cantidad <= 0))
                throw new Exception("Las cantidades deben ser mayores que cero.");

            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                cn.Open();

                using (SqlTransaction transaccion = cn.BeginTransaction())
                {
                    try
                    {
                        decimal total = 0;

                        List<(int IdProducto, int Cantidad, decimal Precio)> detalles
                            = new List<(int, int, decimal)>();

                        // 1. Verificar productos y existencias
                        foreach (var item in items)
                        {
                            string sqlBuscar = @"
                                SELECT Precio, Stock
                                FROM Producto WITH (UPDLOCK, ROWLOCK)
                                WHERE IdProducto = @id";

                            decimal precio;
                            int stock;

                            using (SqlCommand cmd = new SqlCommand(
                                sqlBuscar, cn, transaccion))
                            {
                                cmd.Parameters.AddWithValue("@id", item.IdProducto);

                                using (SqlDataReader reader = cmd.ExecuteReader())
                                {
                                    if (!reader.Read())
                                        throw new Exception("Producto no encontrado.");

                                    precio = reader.GetDecimal(0);
                                    stock = reader.GetInt32(1);
                                }
                            }

                            if (stock < item.Cantidad)
                                throw new Exception(
                                    "Inventario insuficiente para el producto "
                                    + item.IdProducto);

                            // 2. Descontar inventario
                            string sqlStock = @"
                                UPDATE Producto
                                SET Stock = Stock - @cantidad
                                WHERE IdProducto = @id
                                AND Stock >= @cantidad";

                            using (SqlCommand cmd = new SqlCommand(
                                sqlStock, cn, transaccion))
                            {
                                cmd.Parameters.AddWithValue("@cantidad", item.Cantidad);
                                cmd.Parameters.AddWithValue("@id", item.IdProducto);

                                if (cmd.ExecuteNonQuery() == 0)
                                    throw new Exception("No se pudo actualizar el inventario.");
                            }

                            total += precio * item.Cantidad;

                            detalles.Add((
                                item.IdProducto,
                                item.Cantidad,
                                precio
                            ));
                        }

                        // 3. Registrar venta
                        int idVenta;

                        string sqlVenta = @"
                            INSERT INTO Venta (IdCliente, Fecha, Total)
                            OUTPUT INSERTED.IdVenta
                            VALUES (@cliente, GETDATE(), @total)";

                        using (SqlCommand cmd = new SqlCommand(
                            sqlVenta, cn, transaccion))
                        {
                            cmd.Parameters.AddWithValue("@cliente", idCliente);
                            cmd.Parameters.AddWithValue("@total", total);

                            idVenta = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // 4. Registrar detalles
                        foreach (var detalle in detalles)
                        {
                            string sqlDetalle = @"
                                INSERT INTO DetalleVenta
                                (IdVenta, IdProducto, Cantidad, PrecioUnitario)
                                VALUES
                                (@venta, @producto, @cantidad, @precio)";

                            using (SqlCommand cmd = new SqlCommand(
                                sqlDetalle, cn, transaccion))
                            {
                                cmd.Parameters.AddWithValue("@venta", idVenta);
                                cmd.Parameters.AddWithValue("@producto", detalle.IdProducto);
                                cmd.Parameters.AddWithValue("@cantidad", detalle.Cantidad);
                                cmd.Parameters.AddWithValue("@precio", detalle.Precio);

                                cmd.ExecuteNonQuery();
                            }
                        }

                        // 5. Confirmar transacción
                        transaccion.Commit();

                        return idVenta;
                    }
                    catch
                    {
                        transaccion.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}

