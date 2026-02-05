using LogicaDatos.Interfaces;
using LogicaNegocio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.CasosDeUso.CUCliente
{
    public class CUListarClientes : ICUListarClientes
    {
        private readonly IClienteDatos _clienteDatos;
        public CUListarClientes(IClienteDatos clienteDatos)
        {
            _clienteDatos = clienteDatos;
        }
        public List<UsuarioCliente> GetClientes()
        {
            return _clienteDatos.ListarClientes();
        }
    }
}
