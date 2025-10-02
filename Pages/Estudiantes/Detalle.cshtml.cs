using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProyectoWeb.Datos;

namespace ProyectoWeb.Pages.Estudiantes
{
    public class DetalleModel : PageModel
    {
        private readonly Contexto _contexto;

        public DetalleModel(Contexto contexto)
        {
            _contexto = contexto;
        }

        [BindProperty]
        public ProyectoWeb.Models.Estudiante Estudiante { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Estudiante = await _contexto.Estudiantes.FirstOrDefaultAsync(e => e.Id == id);
            if (Estudiante == null)
            {
                return NotFound();
            }

            return Page();
        }
    }
}
