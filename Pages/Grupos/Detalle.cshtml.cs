using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProyectoWeb.Datos;

namespace ProyectoWeb.Pages.Grupos
{
    public class DetalleGrupo : PageModel
    {
        private readonly Contexto _contexto;

        public DetalleGrupo(Contexto contexto)
        {
            _contexto = contexto;
        }

        [BindProperty]
        public ProyectoWeb.Models.Grupo Grupos { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Grupos = await _contexto.Grupos.FirstOrDefaultAsync(e => e.Id == id);
            if (Grupos == null)
            {
                return NotFound();
            }

            return Page();
        }
    }
}
