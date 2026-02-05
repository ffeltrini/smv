using LogicaDatos.Interfaces;
using LogicaNegocio.Entidades;
using System.Collections.Generic;

namespace LogicaAplicacion.CasosDeUso.CURol
{
    public class CUListarRoles : ICUListarRoles
    {
        private readonly IRolDatos _rolDatos;

        public CUListarRoles(IRolDatos rolDatos)
        {
            _rolDatos = rolDatos;
        }

        public List<Rol> GetRoles()
        {
            return _rolDatos.ListarRoles();
        }
    }
}
