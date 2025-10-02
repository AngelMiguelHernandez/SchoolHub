using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProyectoWeb.Datos;

namespace ProyectoWeb.Pages.Estudiantes
{
    public class CrearModel : PageModel
    {
        private readonly Contexto _contexto;

        public CrearModel(Contexto contexto)
        {
            _contexto = contexto;
        }

        [BindProperty]
        public ProyectoWeb.Models.Estudiante Estudiante { get; set; }
        public IActionResult OnGet()
        {
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Asignar la fecha y hora actual al campo FechaInscripcion
            Estudiante.FechaInscripcion = DateTime.Now;

            _contexto.Estudiantes.Add(Estudiante);
            await _contexto.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
