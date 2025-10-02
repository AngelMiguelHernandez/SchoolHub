using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProyectoWeb.Datos;
using ProyectoWeb.Models;

namespace ProyectoWeb.Pages.GrupoEstudiante
{
    public class DeleteModel : PageModel
    {
        private readonly Contexto _context;

        public DeleteModel(Contexto context)
        {
            _context = context;
        }

        [BindProperty]
        public EstudianteGrupo EstudianteGrupo { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            EstudianteGrupo = await _context.EstudiantesGrupos
                .Include(e => e.Estudiante)
                .Include(g => g.Grupos)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (EstudianteGrupo == null)
            {
                return NotFound();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var estudianteGrupo = await _context.EstudiantesGrupos.FindAsync(id);

            if (estudianteGrupo == null)
            {
                return NotFound();
            }

            _context.EstudiantesGrupos.Remove(estudianteGrupo);
            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }
    }
}
