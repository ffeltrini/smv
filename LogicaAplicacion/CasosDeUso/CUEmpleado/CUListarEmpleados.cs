using LogicaDatos.Interfaces;
using LogicaNegocio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.CasosDeUso.CUEmpleado
{
    public class CUListarEmpleados : ICUListarEmpleados
    {
        private readonly IEmpleadoDatos _empleadoDatos;

        public CUListarEmpleados(IEmpleadoDatos empleadoDatos)
        {
            _empleadoDatos = empleadoDatos;
        }

        public List<UsuarioEmpleado> GetEmpleados()
        {
            return _empleadoDatos.ListarEmpleados();
        }
    }
}
