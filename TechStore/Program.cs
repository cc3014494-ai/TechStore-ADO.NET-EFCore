

using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using TechStore.Pruebas;
using TechStore.ADO_NET;

Console.WriteLine("====================================");
Console.WriteLine("       SISTEMA TECHSTORE");
Console.WriteLine("====================================");

// Ejecutar las pruebas de rendimiento
PruebasRendimiento pruebas = new PruebasRendimiento();
pruebas.EjecutarPruebas();

// Prueba de transacción con stock insuficiente
Console.WriteLine("\n====================================");
Console.WriteLine("   PRUEBA DE TRANSACCION DE VENTAS");
Console.WriteLine("====================================");

VentaRepositorioAdo repositorio = new VentaRepositorioAdo();
Conexion conexion = new Conexion();

try
{
    List<int> productos = new List<int>();

    using (SqlConnection cn = conexion.ObtenerConexion())
    {
        cn.Open();

        string sql = @"
            SELECT TOP 2 IdProducto
            FROM Producto
            WHERE Stock > 0
            ORDER BY IdProducto";

        using (SqlCommand cmd = new SqlCommand(sql, cn))
        using (SqlDataReader reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                productos.Add(reader.GetInt32(0));
            }
        }
    }

    if (productos.Count < 2)
    {
        Console.WriteLine("No hay suficientes productos para realizar la prueba.");
    }
    else
    {
        Console.WriteLine("Intentando registrar una venta con stock insuficiente...");

        try
        {
            int idVenta = repositorio.RegistrarVenta(
                1,
                new List<(int IdProducto, int Cantidad)>
                {
                    (productos[0], 1),
                    (productos[1], int.MaxValue)
                }
            );

            Console.WriteLine("Venta registrada. ID: " + idVenta);
        }
        catch (Exception ex)
        {
            Console.WriteLine("\nVENTA CANCELADA CORRECTAMENTE.");
            Console.WriteLine("Motivo: " + ex.Message);
            Console.WriteLine("Se ejecuto Rollback para revertir los cambios.");
        }
    }
}
catch (Exception ex)
{
    Console.WriteLine("Error en la prueba: " + ex.Message);
}

Console.WriteLine("\n====================================");
Console.WriteLine("       PRUEBAS FINALIZADAS");
Console.WriteLine("====================================");

Console.WriteLine("\nPresiona una tecla para salir.");
Console.ReadKey();
