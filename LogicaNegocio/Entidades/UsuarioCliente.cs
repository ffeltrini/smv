using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocio.Entidades
{
    public class UsuarioCliente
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


        public string LicenciaId { get; set; }
        public DateTime FechaInicio { get; set; }
        public bool Frecuente { get; set; }
        public string Actividad { get; set; }
        public int Puntos { get; set; }
    }
}
