using Microsoft.EntityFrameworkCore;
using TechStoreDatabaseFirst.Modelos;

using var db = new TechStoreDatabaseFirstContext();

var productos = db.Productos
    .Take(10)
    .ToList();

Console.WriteLine("================================");
Console.WriteLine(" TECHSTORE - DATABASE FIRST");
Console.WriteLine("================================");

foreach (var producto in productos)
{
    Console.WriteLine(
        $"{producto.IdProducto} - {producto.Nombre} - {producto.Precio}"
    );
}

Console.WriteLine("================================");
Console.WriteLine("Consulta finalizada.");