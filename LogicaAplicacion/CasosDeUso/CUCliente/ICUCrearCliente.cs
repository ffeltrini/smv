using LogicaNegocio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.CasosDeUso.CUCliente
{
    public interface ICUCrearCliente
    {
        void CreateCliente(Usuario usuario, Cliente cliente);
    }
}
