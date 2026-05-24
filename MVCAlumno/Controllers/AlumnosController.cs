using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCAlumno.Data;
using MVCAlumno.Models;
using MVCAlumno.ViewModels;

namespace MVCAlumno.Controllers
{
    [Authorize] // Bloquea el acceso a usuarios no logueados
    public class AlumnosController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AlumnosController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: Alumnos con búsqueda y paginación
        public async Task<IActionResult> Index(string searchTerm, string carreraFiltro, int? semestreFiltro, int? pagina)
        {
            var query = _context.Alumnos.AsQueryable();

            // Lógica de Filtros
            if (!string.IsNullOrEmpty(searchTerm))
                query = query.Where(a => a.Nombre.Contains(searchTerm) || a.Correo.Contains(searchTerm));

            if (!string.IsNullOrEmpty(carreraFiltro))
                query = query.Where(a => a.Carrera == carreraFiltro);

            if (semestreFiltro.HasValue)
                query = query.Where(a => a.Semestre == semestreFiltro.Value);

            // Paginación
            int registrosPorPagina = 5;
            int paginaActual = pagina ?? 1;
            int totalRegistros = await query.CountAsync();

            var alumnos = await query
                .OrderBy(a => a.Nombre)
                .Skip((paginaActual - 1) * registrosPorPagina)
                .Take(registrosPorPagina)
                .ToListAsync();

            var viewModel = new AlumnoIndexViewModel
            {
                Alumnos = alumnos,
                SearchTerm = searchTerm,
                CarreraFiltro = carreraFiltro,
                SemestreFiltro = semestreFiltro,
                PaginaActual = paginaActual,
                TotalPaginas = (int)Math.Ceiling((double)totalRegistros / registrosPorPagina),
                Carreras = await _context.Alumnos.Select(a => a.Carrera).Distinct().ToListAsync()
            };

            return View(viewModel);
        }

        // GET: Alumnos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var alumno = await _context.Alumnos
                .Include(a => a.AlumnoMaterias)
                .ThenInclude(am => am.Materia)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (alumno == null) return NotFound();

            return View(alumno);
        }

        // Solo Administradores pueden crear
        [Authorize(Roles = "Administrador")]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Create(Alumnos alumno, IFormFile? foto)
        {
            if (ModelState.IsValid)
            {
                if (foto != null)
                {
                    alumno.FotoUrl = await GuardarImagen(foto);
                }

                _context.Add(alumno);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(alumno);
        }

        // Profesores y Admins pueden editar
        [Authorize(Roles = "Administrador,Profesor")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var alumno = await _context.Alumnos.FindAsync(id);
            return alumno == null ? NotFound() : View(alumno);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador,Profesor")]
        public async Task<IActionResult> Edit(int id, Alumnos alumno, IFormFile? foto)
        {
            if (id != alumno.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    if (foto != null)
                    {
                        // Lógica para borrar foto anterior y subir la nueva
                        alumno.FotoUrl = await GuardarImagen(foto);
                    }
                    _context.Update(alumno);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AlumnoExists(alumno.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(alumno);
        }

        // Método auxiliar para procesar imágenes
        private async Task<string> GuardarImagen(IFormFile foto)
        {
            string folder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads/alumnos");
            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

            string fileName = Guid.NewGuid().ToString() + "_" + foto.FileName;
            string filePath = Path.Combine(folder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await foto.CopyToAsync(stream);
            }
            return "/uploads/alumnos/" + fileName;
        }

        private bool AlumnoExists(int id) => _context.Alumnos.Any(e => e.Id == id);
    }
}