using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TechStore.Modelos;

namespace TechStore.Interfaces
{
    public interface IProductoRepositorio
    {
        List<Producto> ObtenerTodos();

        Producto? ObtenerPorId(int id);

        List<Producto> Buscar(string texto, int? idCategoria);

        int Agregar(Producto producto);

        bool Actualizar(Producto producto);

        bool Eliminar(int id);

        int AjustarPrecios(int idCategoria, decimal porcentaje);

        List<ReporteCategoria> ReporteVentasPorCategoria(
            DateTime desde, DateTime hasta);
    }
}
