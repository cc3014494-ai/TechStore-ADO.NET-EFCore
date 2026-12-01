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
    public class ProductoRepositorioEf : IProductoRepositorio
    {
        private readonly TechStoreContext db;

        public ProductoRepositorioEf()
        {
            db = new TechStoreContext(ConexionEf.ObtenerOpciones());
        }

        public List<Producto> ObtenerTodos()
        {
            return db.Productos
                .AsNoTracking()
                .ToList();
        }

        public Producto? ObtenerPorId(int id)
        {
            return db.Productos
                .FirstOrDefault(p => p.IdProducto == id);
        }

        public List<Producto> Buscar(string texto, int? idCategoria)
        {
            var consulta = db.Productos.AsQueryable();

            if (!string.IsNullOrWhiteSpace(texto))
            {
                consulta = consulta.Where(p =>
                    p.Nombre.Contains(texto) ||
                    p.Codigo.Contains(texto));
            }

            if (idCategoria.HasValue)
            {
                consulta = consulta.Where(p =>
                    p.IdCategoria == idCategoria.Value);
            }

            return consulta.AsNoTracking().ToList();
        }

        public int Agregar(Producto producto)
        {
            db.Productos.Add(producto);
            db.SaveChanges();

            return producto.IdProducto;
        }

        public bool Actualizar(Producto producto)
        {
            var existente = db.Productos.Find(producto.IdProducto);

            if (existente == null)
                return false;

            existente.Codigo = producto.Codigo;
            existente.Nombre = producto.Nombre;
            existente.Precio = producto.Precio;
            existente.Stock = producto.Stock;
            existente.IdCategoria = producto.IdCategoria;

            db.SaveChanges();

            return true;
        }

        public bool Eliminar(int id)
        {
            var producto = db.Productos.Find(id);

            if (producto == null)
                return false;

            db.Productos.Remove(producto);

            try
            {
                db.SaveChanges();
                return true;
            }
            catch (DbUpdateException)
            {
                db.Entry(producto).State = EntityState.Unchanged;
                return false;
            }
        }

        public int AjustarPrecios(int idCategoria, decimal porcentaje)
        {
            if (porcentaje <= -100)
                throw new ArgumentException("El porcentaje debe ser mayor que -100.");

            return db.Productos
                .Where(p => p.IdCategoria == idCategoria)
                .ExecuteUpdate(actualizacion =>
                    actualizacion.SetProperty(
                        p => p.Precio,
                        p => p.Precio * (1 + porcentaje / 100m)
                    ));
        }

        public List<ReporteCategoria> ReporteVentasPorCategoria(
            DateTime desde, DateTime hasta)
        {
            return db.DetallesVenta
                .Where(d => d.Venta != null &&
                            d.Venta.Fecha >= desde &&
                            d.Venta.Fecha < hasta)
                .GroupBy(d => d.Producto!.Categoria!.Nombre)
                .Select(grupo => new ReporteCategoria
                {
                    Categoria = grupo.Key,
                    UnidadesVendidas = grupo.Sum(d => d.Cantidad),
                    TotalVendido = grupo.Sum(
                        d => d.Cantidad * d.PrecioUnitario)
                })
                .ToList();
        }
    }
}