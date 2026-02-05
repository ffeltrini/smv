namespace smv.Models.Cliente
{
    public class ClienteListarVM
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
        public string LicenciaId { get; set; }
        public DateTime FechaInicio { get; set; }
        public string FechaInicioTexto => FechaInicio.ToString("dd/MM/yyyy");
        public bool Frecuente { get; set; }
        public string FrecuenteTexto => Frecuente ? "Sí" : "No";
        public string Actividad { get; set; }
        public int Puntos { get; set; }
    }

}
