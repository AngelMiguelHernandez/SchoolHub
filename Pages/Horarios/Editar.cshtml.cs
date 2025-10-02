using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyectoWeb.Datos;
using ProyectoWeb.Models;
using System.Threading.Tasks;
using System.Linq;

namespace ProyectoWeb.Pages.Horarios
{
    public class EditModel : PageModel
    {
        private readonly Contexto _context;

        public EditModel(Contexto context)
        {
            _context = context;
        }

        [BindProperty]
        public Horario Horario { get; set; }

        public SelectList Profesores { get; set; }
        public SelectList Asignaturas { get; set; }
        public SelectList Grupos { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Horario = await _context.Horarios
                .Include(h => h.Profesor)
                .Include(h => h.Asignatura)
                .Include(h => h.Grupo)
                .FirstOrDefaultAsync(h => h.Id == id);

            if (Horario == null)
                return NotFound();

            Profesores = new SelectList(_context.Profesores, "Id", "Nombre");
            Asignaturas = new SelectList(_context.Asignaturas, "Id", "Nombre");
            Grupos = new SelectList(_context.Grupos, "Id", "Nombre");

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            _context.Attach(Horario).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Horarios.Any(h => h.Id == Horario.Id))
                    return NotFound();
                else
                    throw;
            }

            return RedirectToPage("./Index");
        }
    }
}
