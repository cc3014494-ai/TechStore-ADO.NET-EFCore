using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace TechStore.EntityFramework
{
    public class ConexionEf
    {
        public static DbContextOptions<TechStoreContext> ObtenerOpciones()
        {
            var opciones = new DbContextOptionsBuilder<TechStoreContext>();

            opciones.UseSqlServer(
                "Server=MSI;Database=TechStoreDB_EF;Trusted_Connection=True;TrustServerCertificate=True;"
            );

            return opciones.Options;
        }
    }
}