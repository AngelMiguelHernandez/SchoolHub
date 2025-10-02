using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProyectoWeb.Datos;
using ProyectoWeb.Models;
using System.Threading.Tasks;

namespace ProyectoWeb.Pages.Asignaturas
{
    public class BorrarModel : PageModel
    {
        private readonly Contexto _contexto;

        public BorrarModel(Contexto contexto)
        {
            _contexto = contexto;
        }

        [BindProperty]
        public Asignatura Asignatura { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            Asignatura = await _contexto.Asignaturas.FindAsync(id);

            if (Asignatura == null)
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
                return NotFound();

            var asignaturaDesdeDb = await _contexto.Asignaturas.FindAsync(id);

            if (asignaturaDesdeDb == null)
                return NotFound();

            _contexto.Asignaturas.Remove(asignaturaDesdeDb);
            await _contexto.SaveChangesAsync();

            return RedirectToPage("Index");
        }
    }
}
