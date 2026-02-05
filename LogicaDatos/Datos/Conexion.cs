using Microsoft.Extensions.Configuration;

namespace LogicaDatos.Datos
{
    public class Conexion
    {
        public string CadenaSQL { get; }

        public Conexion(IConfiguration configuration)
        {
            CadenaSQL = configuration.GetConnectionString("CadenaSQL");
        }
    }
}
