using LogicaNegocio.Entidades;

namespace smv.Models.Empleado
{
    public class EmpleadoListarVM
    {
        public int Id { get; set; }
        public string Cedula { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Correo { get; set; }
        public string PasswordHash { get; set; }
        public int RolId { get; set; }
        public string RolNombre { get; set; }
        public bool Activo { get; set; }
        public string ActivoTexto => Activo ? "Sí" : "No";


        public int CargoId { get; set; }
        public string NombreCargo { get; set; }
        public string Foto { get; set; }
        public DateTime FechaIngreso { get; set; }
        public decimal Salario { get; set; }
        public decimal BonoPorcentaje { get; set; }
    }
}
