using LogicaDatos.Interfaces;
using LogicaNegocio.Entidades;
using LogicaAplicacion.Seguridad;

namespace LogicaAplicacion.CasosDeUso.CUUsuario
{
    public class CUAutenticarUsuario : ICUAutenticarUsuario
    {
        private readonly IUsuarioDatos _usuarioDatos;

        public CUAutenticarUsuario(IUsuarioDatos usuarioDatos)
        {
            _usuarioDatos = usuarioDatos;
        }

        public Usuario? Autenticar(string correo, string passwordPlano)
        {
            var usuario = _usuarioDatos.ObtenerUsuario(correo);

            if (usuario == null || !usuario.Activo)
                return null;

            if (!PasswordHelper.Verificar(passwordPlano, usuario.PasswordHash))
                return null;

            // ✅ Autenticación exitosa
            return usuario;
        }
    }
}
