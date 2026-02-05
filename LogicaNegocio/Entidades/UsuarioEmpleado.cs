using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocio.Entidades
{
    public class UsuarioEmpleado
    {
        public int Id { get; set; }
        public string Cedula { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Correo { get; set; }
        public string PasswordHash { get; set; }
        public Rol Rol { get; set; }
        public bool Activo { get; set; }


        public Cargo Cargo { get; set; }
        public string Foto { get; set; }
        public DateTime FechaIngreso { get; set; }
        public decimal Salario { get; set; }
        public decimal BonoPorcentaje { get; set; }
    }
}
