using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProyectoWeb.Datos;
using ProyectoWeb.Models;
using System.Threading.Tasks;

namespace ProyectoWeb.Pages.Asignaturas
{
    public class CrearModel : PageModel
    {
        private readonly Contexto _contexto;

        public CrearModel(Contexto contexto)
        {
            _contexto = contexto;
        }

        [BindProperty]
        public Asignatura Asignatura { get; set; }

        // Para llenar el dropdown de profesores
        public SelectList ProfesoresLista { get; set; }

        public IActionResult OnGet()
        {
            // Cargar lista de profesores para el dropdown
            ProfesoresLista = new SelectList(_contexto.Profesores, "Id", "Nombre");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ProfesoresLista = new SelectList(_contexto.Profesores, "Id", "Nombre", Asignatura.ProfesorId);
                return Page();
            }

            _contexto.Asignaturas.Add(Asignatura);
            await _contexto.SaveChangesAsync();
            return RedirectToPage("Index"); 
        }
    }
}
