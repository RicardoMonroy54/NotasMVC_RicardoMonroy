// ---------------------------------------------------------------
//  CREADO POR RICARDO MONROY 
//
// Si estás leyendo esto, profe… sepa que no fue fácil.  
// Hubo lágrimas, desvelos, cafés fríos y más errores de compilación 
// que líneas de código. 
//
// Este proyecto sobrevivió a migraciones imposibles, 
// dependencias rebeldes y versiones que se negaban a coexistir.  
// Pero contra todo pronóstico... la nota definitiva fue calculada. 
//
// Algunos dirán que fue suerte, otros que fue ChatGPT…  
// la verdad es que fue una mezcla de fe, café y pura terquedad. 
//
// Si este código corre, es lógica.  
// Si calcula bien... es arte
//
// – Ricardo Monroy, programando con fe.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NotasMVC.Data;
using NotasMVC.Models;

namespace NotasMVC.Controllers
{
    public class EstudiantesController : Controller
    {
        private readonly AppDbContext _context;

        public EstudiantesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Estudiantes
        public async Task<IActionResult> Index()
        {
            return View(await _context.Estudiantes.ToListAsync());
        }

        // GET: Estudiantes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var estudiante = await _context.Estudiantes
                .FirstOrDefaultAsync(m => m.Id == id);
            if (estudiante == null)
            {
                return NotFound();
            }

            return View(estudiante);
        }

        // GET: Estudiantes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Estudiantes/Create
       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nombre,Corte1,Corte2,Corte3,Definitiva")] Estudiante estudiante)
        {
            if (ModelState.IsValid)
            {
                estudiante.Definitiva = CalculadoraNotas.CalcularDefinitiva(
    estudiante.Corte1, estudiante.Corte2, estudiante.Corte3);

                // 👉 Cálculo automático de la definitiva
                estudiante.Definitiva = (estudiante.Corte1 * 0.15m)
                                      + (estudiante.Corte2 * 0.35m)
                                      + (estudiante.Corte3 * 0.50m);
               

                _context.Add(estudiante);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(estudiante);
        }


        // GET: Estudiantes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var estudiante = await _context.Estudiantes.FindAsync(id);
            if (estudiante == null)
            {
                return NotFound();
            }
            return View(estudiante);
        }

        // POST: Estudiantes/Edit/5
       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Corte1,Corte2,Corte3,Definitiva")] Estudiante estudiante)
        {
            if (id != estudiante.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Recalcular definitiva antes de guardar
                    estudiante.Definitiva = (estudiante.Corte1 * 0.15m)
                                          + (estudiante.Corte2 * 0.35m)
                                          + (estudiante.Corte3 * 0.50m);

                    _context.Update(estudiante);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EstudianteExists(estudiante.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(estudiante);
        }


        // GET: Estudiantes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var estudiante = await _context.Estudiantes
                .FirstOrDefaultAsync(m => m.Id == id);
            if (estudiante == null)
            {
                return NotFound();
            }

            return View(estudiante);
        }

        // POST: Estudiantes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var estudiante = await _context.Estudiantes.FindAsync(id);
            if (estudiante != null)
            {
                _context.Estudiantes.Remove(estudiante);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EstudianteExists(int id)
        {
            return _context.Estudiantes.Any(e => e.Id == id);
        }
    }
}
