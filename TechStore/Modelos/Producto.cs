using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechStore.Modelos
{
    public class Producto
    {
        public int IdProducto { get; set; }

        public string Codigo { get; set; } = "";

        public string Nombre { get; set; } = "";

        public decimal Precio { get; set; }

        public int Stock { get; set; }

        public int IdCategoria { get; set; }

        public Categoria? Categoria { get; set; }

        public string? Marca { get; set; }
    }
}
