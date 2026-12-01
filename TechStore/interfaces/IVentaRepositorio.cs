using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TechStore.Modelos;

namespace TechStore.Interfaces
{
    public interface IVentaRepositorio
    {
        int RegistrarVenta(
            int idCliente,
            List<(int IdProducto, int Cantidad)> items
        );
    }
}
