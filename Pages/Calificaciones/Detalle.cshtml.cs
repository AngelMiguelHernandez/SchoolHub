using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProyectoWeb.Datos;
using ProyectoWeb.Models;
using System.Threading.Tasks;

namespace ProyectoWeb.Pages.Calificaciones
{
    public class DetailsModel : PageModel
    {
        private readonly Contexto _context;

        public DetailsModel(Contexto context)
        {
            _context = context;
        }

        public Calificacion Calificacion { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            Calificacion = await _context.Calificaciones
                .Include(c => c.Estudiante)
                .Include(c => c.Asignatura)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (Calificacion == null) return NotFound();

            return Page();
        }
    }
}
