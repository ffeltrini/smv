using LogicaAplicacion.CasosDeUso.CUCliente;
using LogicaNegocio.Entidades;
using Microsoft.AspNetCore.Mvc;
using smv.Models.Cliente;

namespace smv.Controllers
{
    public class ClienteController : Controller
    {
        private readonly ICUListarClientes _cuListarClientes;
        private readonly ICUCrearCliente _cuCrearCliente;


        public ClienteController(ICUListarClientes cuListarClientes, ICUCrearCliente cuCrearCliente)
        {
            _cuListarClientes = cuListarClientes;
            _cuCrearCliente = cuCrearCliente;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetInt32("UsuarioId") == null)
            {
                return RedirectToAction("Login", "Auth");
            }
            var clientes = _cuListarClientes.GetClientes();

            var modelo = clientes.Select(c => new ClienteListarVM
            {
                Id = c.Id,
                Cedula = c.Cedula,
                Nombre = c.Nombre,
                Apellido = c.Apellido,
                FechaNacimiento = c.FechaNacimiento,
                Correo = c.Correo,
                PasswordHash = c.PasswordHash,
                RolId = c.Rol.Id,
                RolNombre = c.Rol.Nombre,
                Activo = c.Activo,

                LicenciaId = c.LicenciaId,
                FechaInicio = c.FechaInicio,
                Frecuente = c.Frecuente,
                Actividad = c.Actividad,
                Puntos = c.Puntos,
            }).ToList();

            return View(modelo);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(ClienteCrearVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var usuario = new Usuario
            {
                Cedula = vm.Cedula,
                Nombre = vm.Nombre,
                Apellido = vm.Apellido,
                FechaNacimiento = vm.FechaNacimiento,
                Correo = vm.Correo,
                PasswordHash = vm.Password,
                Activo = true
            };

            var cliente = new Cliente
            {
                LicenciaId = vm.LicenciaId,
                FechaInicio = vm.FechaInicio,
                Frecuente = vm.Frecuente,
                Actividad = vm.Actividad
            };

            _cuCrearCliente.CreateCliente(usuario, cliente);

            return RedirectToAction(nameof(Index));
        }

    }

}
