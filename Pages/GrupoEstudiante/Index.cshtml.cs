using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProyectoWeb.Datos;
using ProyectoWeb.Models;

namespace ProyectoWeb.Pages.GrupoEstudiante
{
    [Authorize]

    public class IndexModel : PageModel
    {
        private readonly Contexto _context;

        public IndexModel(Contexto context)
        {
            _context = context;
        }

        public IList<EstudianteGrupo> EstudianteGrupoList { get; set; }

        public async Task OnGetAsync()
        {
            Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
            Response.Headers["Pragma"] = "no-cache";
            Response.Headers["Expires"] = "0";
            EstudianteGrupoList = await _context.EstudiantesGrupos
                .Include(e => e.Estudiante)
                .Include(g => g.Grupos)
                .ToListAsync();
        }
    }
}
