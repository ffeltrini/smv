using LogicaDatos.Interfaces;
using LogicaNegocio.Entidades;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.CasosDeUso.CURol
{
    public class CUCrearRol : ICUCrearRol
    {
        private readonly IRolDatos _rolDatos;
        public CUCrearRol(IRolDatos rolDatos)
        {
            _rolDatos = rolDatos;
        }
        public void CreateRol(Rol rol)
        {
           _rolDatos.CrearRol(rol);
        }
    }
}
