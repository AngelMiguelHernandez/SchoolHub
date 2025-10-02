using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProyectoWeb.Datos;
using ProyectoWeb.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProyectoWeb.Pages.Calificaciones
{
    public class IndexModel : PageModel
    {
        private readonly Contexto _context;

        public IndexModel(Contexto context)
        {
            _context = context;
        }

        public IList<Calificacion> Calificaciones { get; set; }

        public async Task OnGetAsync()
        {
            Calificaciones = await _context.Calificaciones
                .Include(c => c.Estudiante)
                .Include(c => c.Asignatura)
                .ToListAsync();
        }
    }
}
