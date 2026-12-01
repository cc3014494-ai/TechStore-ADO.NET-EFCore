
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using TechStore.ADO_NET;
using TechStore.EntityFramework;
using TechStore.Modelos;

namespace TechStore.Pruebas
{
    public class PruebasRendimiento
    {
        public void EjecutarPruebas()
      
      
        {
            Console.WriteLine("====================================");
            Console.WriteLine("   PRUEBAS DE RENDIMIENTO TECHSTORE");
            Console.WriteLine("====================================");

            ProbarLecturaAdo();
            ProbarLecturaEf();
            ProbarBusquedaPorId();
            ProbarBusquedaPorTextoYCategoria();
            ProbarInsercionProductos();

            Console.WriteLine("\nINICIANDO PRUEBA 6...");
            ProbarAjustePrecios();

            Console.WriteLine("\nINICIANDO PRUEBA 7...");
            ProbarReporteVentas();

            Console.WriteLine("\n====================================");
            Console.WriteLine("       PRUEBAS FINALIZADAS");
            Console.WriteLine("====================================");
        }
        
        

        private void ProbarLecturaAdo()
        {
            Console.WriteLine("\nPRUEBA 1: ADO.NET - LECTURA DE PRODUCTOS");

            ProductoRepositorioAdo repositorio = new ProductoRepositorioAdo();
            repositorio.ObtenerTodos();

            Stopwatch reloj = new Stopwatch();

            for (int i = 1; i <= 5; i++)
            {
                reloj.Restart();
                var productos = repositorio.ObtenerTodos();
                reloj.Stop();

                Console.WriteLine(
                    $"Ejecución {i}: {reloj.ElapsedMilliseconds} ms - {productos.Count} productos");
            }
        }

        private void ProbarLecturaEf()
        {
            Console.WriteLine("\nPRUEBA 2: ENTITY FRAMEWORK - LECTURA DE PRODUCTOS");

            using var db = new TechStoreContext(ConexionEf.ObtenerOpciones());
            db.Productos.AsNoTracking().ToList();

            Stopwatch reloj = new Stopwatch();

            for (int i = 1; i <= 5; i++)
            {
                reloj.Restart();
                var productos = db.Productos.AsNoTracking().ToList();
                reloj.Stop();

                Console.WriteLine(
                    $"Ejecución {i}: {reloj.ElapsedMilliseconds} ms - {productos.Count} productos");
            }
        }

        private void ProbarBusquedaPorId()
        {
            Console.WriteLine("\nPRUEBA 3: BUSQUEDA DE 100 PRODUCTOS POR ID");

            ProductoRepositorioAdo repositorioAdo = new ProductoRepositorioAdo();
            using var db = new TechStoreContext(ConexionEf.ObtenerOpciones());

            Random random = new Random(123);
            List<int> ids = new List<int>();

            for (int i = 0; i < 100; i++)
                ids.Add(random.Next(1, 50001));

            Stopwatch reloj = new Stopwatch();

            reloj.Start();

            foreach (int id in ids)
                repositorioAdo.ObtenerPorId(id);

            reloj.Stop();

            Console.WriteLine(
                $"ADO.NET: {reloj.ElapsedMilliseconds} ms - 100 búsquedas");

            reloj.Restart();

            foreach (int id in ids)
                db.Productos.AsNoTracking()
                    .FirstOrDefault(p => p.IdProducto == id);

            reloj.Stop();

            Console.WriteLine(
                $"Entity Framework: {reloj.ElapsedMilliseconds} ms - 100 búsquedas");
        }

        private void ProbarBusquedaPorTextoYCategoria()
        {
            Console.WriteLine("\nPRUEBA 4: BUSQUEDA POR TEXTO Y CATEGORIA");

            ProductoRepositorioAdo repositorioAdo = new ProductoRepositorioAdo();
            using var db = new TechStoreContext(ConexionEf.ObtenerOpciones());

            Stopwatch reloj = new Stopwatch();

            reloj.Start();

            for (int i = 0; i < 100; i++)
                repositorioAdo.Buscar("Producto", 1);

            reloj.Stop();

            Console.WriteLine(
                $"ADO.NET: {reloj.ElapsedMilliseconds} ms - 100 búsquedas");

            reloj.Restart();

            for (int i = 0; i < 100; i++)
            {
                db.Productos
                    .AsNoTracking()
                    .Where(p => p.Nombre.Contains("Producto") &&
                                p.IdCategoria == 1)
                    .ToList();
            }

            reloj.Stop();

            Console.WriteLine(
                $"Entity Framework: {reloj.ElapsedMilliseconds} ms - 100 búsquedas");
        }

        private void ProbarInsercionProductos()
        {
            Console.WriteLine("\nPRUEBA 5: INSERCION DE 1000 PRODUCTOS");

            ProductoRepositorioAdo repositorioAdo =
                new ProductoRepositorioAdo();

            List<int> idsAdo = new List<int>();

            Stopwatch reloj = new Stopwatch();

            // ADO.NET: insertar uno por uno
            reloj.Start();

            for (int i = 1; i <= 1000; i++)
            {
                Producto producto = new Producto
                {
                    Codigo = "ADO-" + Guid.NewGuid().ToString("N"),
                    Nombre = "Producto Prueba ADO",
                    Precio = 100,
                    Stock = 10,
                    IdCategoria = 1
                };

                int id = repositorioAdo.Agregar(producto);
                idsAdo.Add(id);
            }

            reloj.Stop();

            Console.WriteLine(
                $"ADO.NET: {reloj.ElapsedMilliseconds} ms - 1000 productos insertados");

            // Entity Framework: insertar uno por uno
            using var db = new TechStoreContext(ConexionEf.ObtenerOpciones());

            List<Producto> productosEf = new List<Producto>();

            reloj.Restart();

            for (int i = 1; i <= 1000; i++)
            {
                Producto producto = new Producto
                {
                    Codigo = "EF-" + Guid.NewGuid().ToString("N"),
                    Nombre = "Producto Prueba EF",
                    Precio = 100,
                    Stock = 10,
                    IdCategoria = 1
                };

                db.Productos.Add(producto);
                db.SaveChanges();

                productosEf.Add(producto);
            }

            reloj.Stop();

            Console.WriteLine(
                $"Entity Framework: {reloj.ElapsedMilliseconds} ms - 1000 productos insertados");

            // Eliminar los productos de prueba de ADO.NET
            foreach (int id in idsAdo)
                repositorioAdo.Eliminar(id);

            // Eliminar los productos de prueba de Entity Framework
            db.Productos.RemoveRange(productosEf);
            db.SaveChanges();

            Console.WriteLine("Productos de prueba eliminados correctamente.");
        }


        private void ProbarAjustePrecios()
        {
            Console.WriteLine("\nPRUEBA 6: AJUSTE DE PRECIOS POR CATEGORIA");

            ProductoRepositorioAdo repositorioAdo =
                new ProductoRepositorioAdo();

            using var db = new TechStoreContext(
                ConexionEf.ObtenerOpciones());

            Stopwatch reloj = new Stopwatch();

            // ADO.NET
            reloj.Start();

            repositorioAdo.AjustarPrecios(1, 1);

            reloj.Stop();

            Console.WriteLine(
                $"ADO.NET: {reloj.ElapsedMilliseconds} ms");

            // Entity Framework
            reloj.Restart();

            var productos = db.Productos
                .Where(p => p.IdCategoria == 1)
                .ToList();

            foreach (var producto in productos)
            {
                producto.Precio *= 1.01m;
            }

            db.SaveChanges();

            reloj.Stop();

            Console.WriteLine(
                $"Entity Framework: {reloj.ElapsedMilliseconds} ms");

            Console.WriteLine("Ajuste de precios finalizado.");
        }


        private void ProbarReporteVentas()
        {
            Console.WriteLine("\nPRUEBA 7: REPORTE DE VENTAS POR CATEGORIA");

            ProductoRepositorioAdo repositorioAdo =
                new ProductoRepositorioAdo();

            using var db = new TechStoreContext(
                ConexionEf.ObtenerOpciones());

            DateTime desde = new DateTime(2020, 1, 1);
            DateTime hasta = DateTime.Now.AddDays(1);

            Stopwatch reloj = new Stopwatch();

            // ADO.NET
            reloj.Start();

            var reporteAdo =
                repositorioAdo.ReporteVentasPorCategoria(desde, hasta);

            reloj.Stop();

            Console.WriteLine(
                $"ADO.NET: {reloj.ElapsedMilliseconds} ms - " +
                $"{reporteAdo.Count} categorías");

            // ENTITY FRAMEWORK
            reloj.Restart();

            var reporteEf = (
                from detalle in db.DetallesVenta.AsNoTracking()
                join producto in db.Productos.AsNoTracking()
                    on detalle.IdProducto equals producto.IdProducto
                join categoria in db.Categorias.AsNoTracking()
                    on producto.IdCategoria equals categoria.IdCategoria
                join venta in db.Ventas.AsNoTracking()
                    on detalle.IdVenta equals venta.IdVenta
                where venta.Fecha >= desde && venta.Fecha < hasta
                group detalle by categoria.Nombre into grupo
                select new
                {
                    Categoria = grupo.Key,
                    UnidadesVendidas = grupo.Sum(d => d.Cantidad),
                    TotalVendido = grupo.Sum(d => d.Cantidad * d.PrecioUnitario)
                }
            ).ToList();

            reloj.Stop();

            Console.WriteLine(
                $"Entity Framework: {reloj.ElapsedMilliseconds} ms - " +
                $"{reporteEf.Count} categorías");

            Console.WriteLine("Reporte finalizado.");
        }


    }
}

