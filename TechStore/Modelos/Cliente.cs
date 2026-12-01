using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechStore.Modelos
{
    public class Cliente
    {
        public int IdCliente { get; set; }

        public string Cedula { get; set; } = "";

        public string Nombre { get; set; } = "";

        public string Email { get; set; } = "";
    }
}
