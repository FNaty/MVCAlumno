using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MVCAlumno.Data;
using MVCAlumno.Models;
using Microsoft.AspNetCore.Authorization;

namespace MVCAlumno.Controllers
{
    [Authorize(Roles = "Profesor,Administrador")]
    public class AlumnoMateriasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AlumnoMateriasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: AlumnoMaterias
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.AlumnoMaterias.Include(a => a.Alumno).Include(a => a.Materia);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: AlumnoMaterias/Details/5
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var alumnoMateria = await _context.AlumnoMaterias
                .Include(a => a.Alumno)
                .Include(a => a.Materia)
                .FirstOrDefaultAsync(m => m.AlumnoId == id);
            if (alumnoMateria == null)
            {
                return NotFound();
            }

            return View(alumnoMateria);
        }

        // GET: AlumnoMaterias/Create
        public IActionResult Create()
        {
            ViewData["AlumnoId"] = new SelectList(_context.Alumnos, "Id", "Id");
            ViewData["MateriaId"] = new SelectList(_context.Materias, "Id", "Id");
            return View();
        }

        // POST: AlumnoMaterias/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("AlumnoId,MateriaId")] AlumnoMateria alumnoMateria)
        {
            
                _context.Add(alumnoMateria);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            
            ViewData["AlumnoId"] = new SelectList(_context.Alumnos, "Id", "Id", alumnoMateria.AlumnoId);
            ViewData["MateriaId"] = new SelectList(_context.Materias, "Id", "Id", alumnoMateria.MateriaId);
            }

        // GET: AlumnoMaterias/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var alumnoMateria = await _context.AlumnoMaterias.FindAsync(id);
            if (alumnoMateria == null)
            {
                return NotFound();
            }
            ViewData["AlumnoId"] = new SelectList(_context.Alumnos, "Id", "Id", alumnoMateria.AlumnoId);
            ViewData["MateriaId"] = new SelectList(_context.Materias, "Id", "Id", alumnoMateria.MateriaId);
            return View(alumnoMateria);
        }

        // POST: AlumnoMaterias/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("AlumnoId,MateriaId")] AlumnoMateria alumnoMateria)
        {
            if (id != alumnoMateria.AlumnoId)
            {
                return NotFound();
            }

                try
                {
                    _context.Update(alumnoMateria);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AlumnoMateriaExists(alumnoMateria.AlumnoId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            ViewData["AlumnoId"] = new SelectList(_context.Alumnos, "Id", "Id", alumnoMateria.AlumnoId);
            ViewData["MateriaId"] = new SelectList(_context.Materias, "Id", "Id", alumnoMateria.MateriaId);
            }

        // GET: AlumnoMaterias/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var alumnoMateria = await _context.AlumnoMaterias
                .Include(a => a.Alumno)
                .Include(a => a.Materia)
                .FirstOrDefaultAsync(m => m.AlumnoId == id);
            if (alumnoMateria == null)
            {
                return NotFound();
            }

            return View(alumnoMateria);
        }

        // POST: AlumnoMaterias/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var alumnoMateria = await _context.AlumnoMaterias.FindAsync(id);
            if (alumnoMateria != null)
            {
                _context.AlumnoMaterias.Remove(alumnoMateria);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AlumnoMateriaExists(int id)
        {
            return _context.AlumnoMaterias.Any(e => e.AlumnoId == id);
        }
    }
}
