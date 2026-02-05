using LogicaNegocio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaDatos.Interfaces
{
    public interface IClienteDatos
    {
        List<UsuarioCliente> ListarClientes();
        void CrearCliente(Cliente cliente);
    }
}
