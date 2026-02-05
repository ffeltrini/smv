using LogicaAplicacion.Seguridad;
using LogicaDatos.Interfaces;
using LogicaNegocio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.CasosDeUso.CUCliente
{
    public class CUCrearCliente : ICUCrearCliente
    {
        private readonly IUsuarioDatos _usuarioDatos;
        private readonly IClienteDatos _clienteDatos;
        private readonly IRolDatos _rolDatos;
        public CUCrearCliente(IUsuarioDatos usuarioDatos, IClienteDatos clienteDatos, IRolDatos rolDatos)
        {
            _clienteDatos = clienteDatos;
            _usuarioDatos = usuarioDatos;
            _rolDatos = rolDatos;
        }

        public void CreateCliente(Usuario usuario, Cliente cliente)
        {
            var rolCliente = _rolDatos.ObtenerPorNombre("Cliente");
            usuario.Rol = rolCliente;
            usuario.PasswordHash = PasswordHelper.Hashear(usuario.PasswordHash);

            var usuarioCreado = _usuarioDatos.CrearUsuario(usuario);

            cliente.Id = usuarioCreado.Id;
            _clienteDatos.CrearCliente(cliente);
        }
    }
}
