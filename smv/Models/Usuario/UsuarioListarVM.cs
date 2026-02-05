namespace smv.Models.Usuario
{
    public class UsuarioListarVM
    {
        public int Id { get; set; }
        public string Cedula { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }

        public DateTime FechaNacimiento { get; set; }
        public string FechaNacimientoTexto => FechaNacimiento.ToString("dd/MM/yyyy");

        public string Correo { get; set; }

        public string Rol { get; set; }

        public bool Activo { get; set; }
        public string ActivoTexto => Activo ? "SI" : "NO";
    }
}
