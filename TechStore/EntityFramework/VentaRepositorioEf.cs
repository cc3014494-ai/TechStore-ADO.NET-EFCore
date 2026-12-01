using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TechStore.Interfaces;
using TechStore.Modelos;

namespace TechStore.EntityFramework
{
    public class VentaRepositorioEf : IVentaRepositorio
    {
        private readonly TechStoreContext db;

        public VentaRepositorioEf()
        {
            db = new TechStoreContext(ConexionEf.ObtenerOpciones());
        }

        public int RegistrarVenta(
            int idCliente,
            List<(int IdProducto, int Cantidad)> items)
        {
            if (items == null || items.Count == 0)
                throw new ArgumentException("Debe agregar productos a la venta.");

            using var transaccion = db.Database.BeginTransaction();

            try
            {
                var cliente = db.Clientes.Find(idCliente);

                if (cliente == null)
                    throw new Exception("El cliente no existe.");

                decimal total = 0;

                foreach (var item in items)
                {
                    if (item.Cantidad <= 0)
                        throw new Exception("La cantidad debe ser mayor que cero.");

                    var producto = db.Productos
                        .FirstOrDefault(p => p.IdProducto == item.IdProducto);

                    if (producto == null)
                        throw new Exception("Producto no encontrado.");

                    if (producto.Stock < item.Cantidad)
                        throw new Exception("Stock insuficiente para: " + producto.Nombre);

                    total += producto.Precio * item.Cantidad;
                }

                Venta venta = new Venta
                {
                    IdCliente = idCliente,
                    Fecha = DateTime.Now,
                    Total = total
                };

                db.Ventas.Add(venta);
                db.SaveChanges();

                foreach (var item in items)
                {
                    var producto = db.Productos
                        .First(p => p.IdProducto == item.IdProducto);

                    DetalleVenta detalle = new DetalleVenta
                    {
                        IdVenta = venta.IdVenta,
                        IdProducto = producto.IdProducto,
                        Cantidad = item.Cantidad,
                        PrecioUnitario = producto.Precio
                    };

                    db.DetallesVenta.Add(detalle);

                    producto.Stock -= item.Cantidad;
                }

                db.SaveChanges();

                transaccion.Commit();

                return venta.IdVenta;
            }
            catch
            {
                transaccion.Rollback();
                throw;
            }
        }
    }
}