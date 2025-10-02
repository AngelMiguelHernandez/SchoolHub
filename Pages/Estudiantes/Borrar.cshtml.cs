using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProyectoWeb.Datos;
using Microsoft.EntityFrameworkCore;

namespace ProyectoWeb.Pages.Estudiantes
{
    public class BorrarModel : PageModel
    {
            private readonly Contexto _contexto;

            public BorrarModel(Contexto contexto)
            {
                _contexto = contexto;
            }

            [BindProperty]
            public ProyectoWeb.Models.Estudiante Estudiante { get; set; }
            public async Task<IActionResult> OnGetAsync(int id)
            {
                Estudiante = await _contexto.Estudiantes.FirstOrDefaultAsync(e => e.Id == id);
                if (Estudiante == null)
                {
                    return NotFound();
                }

                return Page();
            }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Estudiante == null)
            {
                return NotFound();
            }

            var estudianteborrar = await _contexto.Estudiantes.FindAsync(Estudiante.Id);

            if (estudianteborrar != null)
            {
                _contexto.Estudiantes.Remove(estudianteborrar);
                await _contexto.SaveChangesAsync(); 
            }

            return RedirectToPage("index");
        }

    }
    }
