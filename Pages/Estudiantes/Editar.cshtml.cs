using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ProyectoWeb.Datos;

namespace ProyectoWeb.Pages.Estudiantes
{
    public class EditarModel : PageModel
    {
        private readonly Contexto _contexto;

        public EditarModel(Contexto contexto)
        {
            _contexto = contexto;
        }

        [BindProperty]
        public ProyectoWeb.Models.Estudiante Estudiante { get; set; }
        public async Task<IActionResult>OnGetAsync(int id)
        {
            Estudiante = await _contexto.Estudiantes.FirstOrDefaultAsync(e => e.Id == id);
            if (Estudiante == null) {
                return NotFound();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            Estudiante.FechaInscripcion = DateTime.Now;
            _contexto.Attach(Estudiante).State = EntityState.Modified;

            try
            {
                await _contexto.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EstudianteExiste(Estudiante.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToPage("index");
        }

            private bool EstudianteExiste(int id)
        {
            return _contexto.Estudiantes.Any(e => e.Id == id);
        }


    }
}
