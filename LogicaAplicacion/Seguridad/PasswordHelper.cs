using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.Seguridad
{
    public static class PasswordHelper
    {
        public static string Hashear(string passwordPlano)
        {
            return BCrypt.Net.BCrypt.HashPassword(passwordPlano);
        }

        public static bool Verificar(string passwordPlano, string hash)
        {
            return BCrypt.Net.BCrypt.Verify(passwordPlano, hash);
        }
    }
}
