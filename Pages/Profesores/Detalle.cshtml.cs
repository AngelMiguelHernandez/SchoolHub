using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProyectoWeb.Datos;

namespace ProyectoWeb.Pages.Profesores
{
    public class DetalleProfesores : PageModel
    {
        private readonly Contexto _contexto;

        public DetalleProfesores(Contexto contexto)
        {
            _contexto = contexto;
        }

        [BindProperty]
        public ProyectoWeb.Models.Profesores Profesores { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Profesores = await _contexto.Profesores.FirstOrDefaultAsync(e => e.Id == id);
            if (Profesores == null)
            {
                return NotFound();
            }

            return Page();
        }
    }
}
