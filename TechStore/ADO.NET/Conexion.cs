using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Data.SqlClient;

namespace TechStore.ADO_NET
{
    public class Conexion
    {
        private string cadenaConexion =
            "Server=MSI;Database=TechStoreDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadenaConexion);
        }

        public bool ProbarConexion()
        {
            try
            {
                using (SqlConnection conexion = ObtenerConexion())
                {
                    conexion.Open();
                    Console.WriteLine("Conexión exitosa.");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("DETALLE DEL ERROR: " + ex.Message);
                return false;
            }
        }
    }
}