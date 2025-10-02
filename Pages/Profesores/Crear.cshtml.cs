using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProyectoWeb.Datos;

namespace ProyectoWeb.Pages.Estudiantes
{
    public class CrearProfesor : PageModel
    {
        private readonly Contexto _contexto;

        public CrearProfesor(Contexto contexto)
        {
            _contexto = contexto;
        }

        [BindProperty]
        public ProyectoWeb.Models.Profesores Profesores { get; set; }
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
            Profesores.FechaIngreso = DateTime.Now;

            _contexto.Profesores.Add(Profesores);
            await _contexto.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
