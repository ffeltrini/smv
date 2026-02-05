using LogicaNegocio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.CasosDeUso.CUUsuario
{
    public interface ICUAutenticarUsuario
    {
        Usuario Autenticar(string correo, string passwordPlano);
    }
}
