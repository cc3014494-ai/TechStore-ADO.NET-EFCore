using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TechStore.EntityFramework
{
    public class TechStoreContextFactory : IDesignTimeDbContextFactory<TechStoreContext>
    {
        public TechStoreContext CreateDbContext(string[] args)
        {
            var opciones = new DbContextOptionsBuilder<TechStoreContext>();

            opciones.UseSqlServer(
                "Server=MSI;Database=TechStoreDB_EF;Trusted_Connection=True;TrustServerCertificate=True;"
            );

            return new TechStoreContext(opciones.Options);
        }
    }
}