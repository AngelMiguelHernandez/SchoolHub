using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProyectoWeb.Datos;

namespace ProyectoWeb.Pages.Estudiantes
{
    [Authorize]

    public class IndexModel : PageModel
    {
        private readonly Contexto _contexto;

        public IndexModel(Contexto contexto)
        {
            _contexto = contexto;
        }

        public IList<ProyectoWeb.Models.Estudiante> Estudiantes { get; set; }
        public async Task OnGet()
        {
            Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
            Response.Headers["Pragma"] = "no-cache";
            Response.Headers["Expires"] = "0";
            Estudiantes = await _contexto.Estudiantes.ToListAsync();
        }
    }
}
