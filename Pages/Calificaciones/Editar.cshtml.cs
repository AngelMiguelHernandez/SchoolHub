using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyectoWeb.Datos;
using ProyectoWeb.Models;
using System.Linq;
using System.Threading.Tasks;

namespace ProyectoWeb.Pages.Calificaciones
{
    public class EditModel : PageModel
    {
        private readonly Contexto _context;

        public EditModel(Contexto context)
        {
            _context = context;
        }

        [BindProperty]
        public Calificacion Calificacion { get; set; }

        public SelectList EstudiantesSelect { get; set; }
        public SelectList AsignaturasSelect { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            Calificacion = await _context.Calificaciones
                .Include(c => c.Estudiante)
                .Include(c => c.Asignatura)
                .FirstOrDefaultAsync(c => c.ID == id);

            if (Calificacion == null) return NotFound();

            EstudiantesSelect = new SelectList(_context.Estudiantes, "Id", "Nombre", Calificacion.ID_Estudiante);
            AsignaturasSelect = new SelectList(_context.Asignaturas, "Id", "Nombre", Calificacion.ID_Asignatura);

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                EstudiantesSelect = new SelectList(_context.Estudiantes, "Id", "Nombre", Calificacion.ID_Estudiante);
                AsignaturasSelect = new SelectList(_context.Asignaturas, "Id", "Nombre", Calificacion.ID_Asignatura);
                return Page();
            }

            _context.Attach(Calificacion).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Calificaciones.Any(c => c.ID == Calificacion.ID))
                    return NotFound();
                else
                    throw;
            }

            return RedirectToPage("Index");
        }
    }
}
