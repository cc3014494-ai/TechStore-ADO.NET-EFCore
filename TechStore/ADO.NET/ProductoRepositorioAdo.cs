using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Data.SqlClient;
using TechStore.Modelos;
using TechStore.Interfaces;

namespace TechStore.ADO_NET
{

    public class ProductoRepositorioAdo : IProductoRepositorio
    {
        private readonly Conexion conexion = new Conexion();

        public List<Producto> ObtenerTodos()
        {
            List<Producto> productos = new List<Producto>();

            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                cn.Open();

                string sql = @"SELECT IdProducto, Codigo, Nombre,
                               Precio, Stock, IdCategoria
                               FROM Producto";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        productos.Add(new Producto
                        {
                            IdProducto = reader.GetInt32(0),
                            Codigo = reader.GetString(1),
                            Nombre = reader.GetString(2),
                            Precio = reader.GetDecimal(3),
                            Stock = reader.GetInt32(4),
                            IdCategoria = reader.GetInt32(5)
                        });
                    }
                }
            }

            return productos;
        }

        public Producto? ObtenerPorId(int id)
        {
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                cn.Open();

                string sql = @"SELECT IdProducto, Codigo, Nombre,
                               Precio, Stock, IdCategoria
                               FROM Producto
                               WHERE IdProducto = @id";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Producto
                            {
                                IdProducto = reader.GetInt32(0),
                                Codigo = reader.GetString(1),
                                Nombre = reader.GetString(2),
                                Precio = reader.GetDecimal(3),
                                Stock = reader.GetInt32(4),
                                IdCategoria = reader.GetInt32(5)
                            };



                        }
                    }
                }
            }

            return null;
        }

        public List<Producto> Buscar(string texto, int? idCategoria)
        {
            List<Producto> productos = new List<Producto>();

            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                cn.Open();

                string sql = @"
            SELECT IdProducto, Codigo, Nombre, Precio, Stock, IdCategoria
            FROM Producto
            WHERE Nombre LIKE @texto
            AND (@categoria IS NULL OR IdCategoria = @categoria)";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@texto", "%" + texto + "%");

                    cmd.Parameters.AddWithValue(
                        "@categoria",
                        (object?)idCategoria ?? DBNull.Value
                    );

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            productos.Add(new Producto
                            {
                                IdProducto = reader.GetInt32(0),
                                Codigo = reader.GetString(1),
                                Nombre = reader.GetString(2),
                                Precio = reader.GetDecimal(3),
                                Stock = reader.GetInt32(4),
                                IdCategoria = reader.GetInt32(5)
                            });
                        }
                    }
                }
            }

            return productos;
        }

        public int Agregar(Producto producto)
        {
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                cn.Open();

                string sql = @"INSERT INTO Producto
        (Codigo, Nombre, Precio, Stock, IdCategoria)
        VALUES (@codigo, @nombre, @precio, @stock, @categoria);
        SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@codigo", producto.Codigo);
                    cmd.Parameters.AddWithValue("@nombre", producto.Nombre);
                    cmd.Parameters.AddWithValue("@precio", producto.Precio);
                    cmd.Parameters.AddWithValue("@stock", producto.Stock);
                    cmd.Parameters.AddWithValue("@categoria", producto.IdCategoria);

                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public bool Actualizar(Producto producto)
        {
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                cn.Open();

                string sql = @"UPDATE Producto
        SET Codigo=@codigo, Nombre=@nombre, Precio=@precio,
            Stock=@stock, IdCategoria=@categoria
        WHERE IdProducto=@id";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@codigo", producto.Codigo);
                    cmd.Parameters.AddWithValue("@nombre", producto.Nombre);
                    cmd.Parameters.AddWithValue("@precio", producto.Precio);
                    cmd.Parameters.AddWithValue("@stock", producto.Stock);
                    cmd.Parameters.AddWithValue("@categoria", producto.IdCategoria);
                    cmd.Parameters.AddWithValue("@id", producto.IdProducto);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Eliminar(int id)
        {
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                cn.Open();

                string sql = "DELETE FROM Producto WHERE IdProducto=@id";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    try
                    {
                        return cmd.ExecuteNonQuery() > 0;
                    }
                    catch (SqlException ex) when (ex.Number == 547)
                    {
                        return false;
                    }
                }
            }
        }

        public int AjustarPrecios(int idCategoria, decimal porcentaje)
        {
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                cn.Open();

                string sql = @"UPDATE Producto
        SET Precio = Precio * (1 + @porcentaje / 100.0)
        WHERE IdCategoria = @categoria";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@porcentaje", porcentaje);
                    cmd.Parameters.AddWithValue("@categoria", idCategoria);

                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public List<ReporteCategoria> ReporteVentasPorCategoria(
            DateTime desde, DateTime hasta)
        {
            List<ReporteCategoria> reporte = new List<ReporteCategoria>();

            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                cn.Open();

                string sql = @"
        SELECT c.Nombre AS Categoria,
               SUM(d.Cantidad) AS UnidadesVendidas,
               SUM(d.Cantidad * d.PrecioUnitario) AS TotalVendido
        FROM Categoria c
        INNER JOIN Producto p ON c.IdCategoria = p.IdCategoria
        INNER JOIN DetalleVenta d ON p.IdProducto = d.IdProducto
        INNER JOIN Venta v ON d.IdVenta = v.IdVenta
        WHERE v.Fecha >= @desde AND v.Fecha < @hasta
        GROUP BY c.Nombre";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@desde", desde);
                    cmd.Parameters.AddWithValue("@hasta", hasta);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            reporte.Add(new ReporteCategoria
                            {
                                Categoria = reader.GetString(0),
                                UnidadesVendidas = reader.GetInt32(1),
                                TotalVendido = reader.GetDecimal(2)
                            });
                        }
                    }
                }
            }

            return reporte;
        }
    }
}