using LogicaAplicacion.Seguridad;
using LogicaDatos.Interfaces;
using LogicaNegocio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.CasosDeUso.CUUsuario
{
    public class CUCrearUsuario : ICUCrearUsuario
    {
        private readonly IUsuarioDatos _usuarioDatos;
        public CUCrearUsuario(IUsuarioDatos usuarioDatos)
        {
            _usuarioDatos = usuarioDatos;
        }
        public Usuario CreateUsuario(Usuario usuario, string password)
        {
            usuario.PasswordHash = PasswordHelper.Hashear(password);
            usuario.Activo = true;

            _usuarioDatos.CrearUsuario(usuario);

            return usuario;
        }
    }
}
