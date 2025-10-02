using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProyectoWeb.Datos;
using ProyectoWeb.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace ProyectoWeb.Pages.Asignaturas
{
    public class DetalleModel : PageModel
    {
        private readonly Contexto _contexto;

        public DetalleModel(Contexto contexto)
        {
            _contexto = contexto;
        }

        public Asignatura Asignatura { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            Asignatura = await _contexto.Asignaturas
                .Include(a => a.Profesor)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (Asignatura == null)
                return NotFound();

            return Page();
        }
    }
}
