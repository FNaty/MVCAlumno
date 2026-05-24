namespace MVCAlumno.Models
{
    public class Alumnos
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Carrera { get; set; }
        public int Semestre { get; set; }
        public string Correo { get; set; }
        public string Telefono { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string? FotoUrl { get; set; }
        public List<AlumnoMateria> AlumnoMaterias { get; set; } = new List<AlumnoMateria>();
    }
}
