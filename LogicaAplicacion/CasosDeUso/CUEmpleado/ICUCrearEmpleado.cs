using LogicaNegocio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.CasosDeUso.CUEmpleado
{
    public interface ICUCrearEmpleado
    {
        void CreateEmpleado(Usuario usuario, Empleado empleado);
    }
}
