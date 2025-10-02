using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProyectoWeb.Datos;

namespace ProyectoWeb.Pages.Grupos
{
    [Authorize]

    public class GruposModel : PageModel
    {
        private readonly Contexto _contexto;

        public GruposModel(Contexto contexto)
        {
            _contexto = contexto;
        }

        public IList<ProyectoWeb.Models.Grupo> Grupos { get; set; }
        public async Task OnGet()
        {
            Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
            Response.Headers["Pragma"] = "no-cache";
            Response.Headers["Expires"] = "0";
            Grupos = await _contexto.Grupos.ToListAsync();
        }
    }
}
