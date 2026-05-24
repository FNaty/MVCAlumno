using MVCAlumno.Models;

namespace MVCAlumno.ViewModels
{
    public class AlumnoIndexViewModel
    {
        public List<Alumnos> Alumnos { get; set; } = new List<Alumnos>();

        // Búsqueda
        public string? SearchTerm { get; set; }

        // Filtros
        public string? CarreraFiltro { get; set; }
        public int? SemestreFiltro { get; set; }

        // Paginación
        public int PaginaActual { get; set; } = 1;
        public int TotalPaginas { get; set; }
        public int RegistrosPorPagina { get; set; } = 5;

        // Listas para los filtros
        public List<string> Carreras { get; set; } = new List<string>();
        public List<int> Semestres { get; set; } = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12 };
    }
}