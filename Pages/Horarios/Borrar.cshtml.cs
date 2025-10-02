using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProyectoWeb.Datos;
using ProyectoWeb.Models;
using System.Threading.Tasks;

namespace ProyectoWeb.Pages.Horarios
{
    public class DeleteModel : PageModel
    {
        private readonly Contexto _context;

        public DeleteModel(Contexto context)
        {
            _context = context;
        }

        [BindProperty]
        public Horario Horario { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Horario = await _context.Horarios
                .Include(h => h.Profesor)
                .Include(h => h.Asignatura)
                .Include(h => h.Grupo)
                .FirstOrDefaultAsync(h => h.Id == id);

            if (Horario == null)
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var horario = await _context.Horarios.FindAsync(Horario.Id);

            if (horario != null)
            {
                _context.Horarios.Remove(horario);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("Index");
        }
    }
}
