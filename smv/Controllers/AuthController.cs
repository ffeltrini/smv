using LogicaAplicacion.CasosDeUso.CUUsuario;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using smv.Models.Auth;

namespace smv.Controllers
{
    public class AuthController : Controller
    {
        private readonly ICUAutenticarUsuario _cuAutenticar;

        public AuthController(ICUAutenticarUsuario cuAutenticar)
        {
            _cuAutenticar = cuAutenticar;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Login(LoginVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var usuario = _cuAutenticar.Autenticar(vm.Correo, vm.Password);

            if (usuario == null)
            {
                ModelState.AddModelError("", "Credenciales inválidas");
                return View(vm);
            }
            // Crear sesión
            HttpContext.Session.SetInt32("UsuarioId", usuario.Id);
            HttpContext.Session.SetString("UsuarioCorreo", usuario.Correo);
            HttpContext.Session.SetString("UsuarioRol", usuario.Rol.Nombre);


            if (usuario.Rol.Nombre == "Administrador")
                return RedirectToAction("Index", "Rol");

            if (usuario.Rol.Nombre == "Cliente")
                return RedirectToAction("Index", "Cliente");

            if (usuario.Rol.Nombre == "Empleado")
                return RedirectToAction("Index", "Empleado");

            return RedirectToAction("Login");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

    }
}
