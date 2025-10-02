using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProyectoWeb.Datos;
using ProyectoWeb.Models;
using System.Threading.Tasks;

namespace ProyectoWeb.Pages.Asignaturas
{
    public class EditarModel : PageModel
    {
        private readonly Contexto _contexto;

        public EditarModel(Contexto contexto)
        {
            _contexto = contexto;
        }

        [BindProperty]
        public Asignatura Asignatura { get; set; }

        public SelectList ProfesoresLista { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            Asignatura = await _contexto.Asignaturas.FindAsync(id);

            if (Asignatura == null)
                return NotFound();

            ProfesoresLista = new SelectList(_contexto.Profesores, "Id", "Nombre", Asignatura.ProfesorId);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ProfesoresLista = new SelectList(_contexto.Profesores, "Id", "Nombre", Asignatura.ProfesorId);
                return Page();
            }

            var asignaturaDesdeDb = await _contexto.Asignaturas.FindAsync(Asignatura.Id);

            if (asignaturaDesdeDb == null)
                return NotFound();

            asignaturaDesdeDb.Nombre = Asignatura.Nombre;
            asignaturaDesdeDb.Descripcion = Asignatura.Descripcion;
            asignaturaDesdeDb.Grado = Asignatura.Grado;
            asignaturaDesdeDb.ProfesorId = Asignatura.ProfesorId;

            await _contexto.SaveChangesAsync();

            return RedirectToPage("Index");
        }
    }
}
