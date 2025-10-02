using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProyectoWeb.Datos;
using ProyectoWeb.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProyectoWeb.Pages.Horarios
{
    [Authorize]

    public class IndexModel : PageModel
    {
        private readonly Contexto _context;

        public IndexModel(Contexto context)
        {
            _context = context;
        }

        public IList<Horario> Horarios { get; set; }

        public async Task OnGetAsync()
        {
            Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
            Response.Headers["Pragma"] = "no-cache";
            Response.Headers["Expires"] = "0";

            Horarios = await _context.Horarios
                .Include(h => h.Profesor)
                .Include(h => h.Asignatura)
                .Include(h => h.Grupo)
                .ToListAsync();
        }
    }

}
