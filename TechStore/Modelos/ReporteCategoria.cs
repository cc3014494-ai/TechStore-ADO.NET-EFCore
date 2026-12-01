using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechStore.Modelos
{
    public class ReporteCategoria
    {
        public string Categoria { get; set; } = "";
        public int UnidadesVendidas { get; set; }
        public decimal TotalVendido { get; set; }
    }
}