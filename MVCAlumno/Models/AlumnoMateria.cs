namespace MVCAlumno.Models
{
    public class AlumnoMateria
    {
        public int AlumnoId { get; set; }
        public Alumnos Alumno { get; set; }

        public int MateriaId { get; set; }
        public Materia Materia { get; set; }
        public List<AlumnoMateria> AlumnoMaterias { get; set; }
    }
}
