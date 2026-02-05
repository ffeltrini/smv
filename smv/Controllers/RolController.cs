using LogicaAplicacion.CasosDeUso.CURol;
using LogicaNegocio.Entidades;
using Microsoft.AspNetCore.Mvc;
using smv.Models.Rol;

namespace smv.Controllers
{
    public class RolController : Controller
    {
        private readonly ICUListarRoles _cuListarRoles;
        private readonly ICUCrearRol _cuCrearRol;   

        public RolController(ICUListarRoles cuListarRoles, ICUCrearRol cuCrearRol)
        {
            _cuListarRoles = cuListarRoles;
            _cuCrearRol = cuCrearRol;
        }

        public IActionResult Index()
        {
            var roles = _cuListarRoles.GetRoles();

            var modelo = roles.Select(r => new RolListarVM
            {
                Id = r.Id,
                Nombre = r.Nombre,
                Descripcion = r.Descripcion
            }).ToList();

            return View("Index",modelo);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(RolCrearVM model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var rol = new Rol
            {
                Nombre = model.Nombre,
                Descripcion = model.Descripcion
            };

            _cuCrearRol.CreateRol(rol);

            return RedirectToAction("Index");
        }
    }
}


