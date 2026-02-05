using LogicaAplicacion.CasosDeUso.CUCliente;
using LogicaAplicacion.CasosDeUso.CUEmpleado;
using Microsoft.AspNetCore.Mvc;
using smv.Models.Cliente;
using smv.Models.Empleado;

namespace smv.Controllers
{
    public class EmpleadoController:Controller
    {
        private readonly ICUListarEmpleados _cuListarEmpleados;

        public EmpleadoController(ICUListarEmpleados cuListarEmpleados)
        {
            _cuListarEmpleados = cuListarEmpleados;
        }

        public IActionResult Index()
        {
            var empleados = _cuListarEmpleados.GetEmpleados();

            var modelo = empleados.Select(e => new EmpleadoListarVM
            {
                Id = e.Id,
                Cedula = e.Cedula,
                Nombre = e.Nombre,
                Apellido = e.Apellido,
                FechaNacimiento = e.FechaNacimiento,
                Correo = e.Correo,
                PasswordHash = e.PasswordHash,
                RolId = e.Rol.Id,
                RolNombre = e.Rol.Nombre,
                Activo = e.Activo,

                CargoId = e.Cargo.Id,
                NombreCargo = e.Cargo.NombreCargo,
                Foto = e.Foto,
                FechaIngreso = e.FechaIngreso,
                Salario = e.Salario,
                BonoPorcentaje = e.BonoPorcentaje
            }).ToList();

            return View(modelo);
        }
    }
}
