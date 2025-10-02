using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProyectoWeb.Datos;
using Microsoft.EntityFrameworkCore;

namespace ProyectoWeb.Pages.Profesores
{
    public class BorrarProfesores : PageModel
    {
            private readonly Contexto _contexto;

            public BorrarProfesores(Contexto contexto)
            {
                _contexto = contexto;
            }

            [BindProperty]
            public ProyectoWeb.Models.Profesores Profesores { get; set; }
            public async Task<IActionResult> OnGetAsync(int id)
            {
                Profesores = await _contexto.Profesores.FirstOrDefaultAsync(e => e.Id == id);
                if (Profesores == null)
                {
                    return NotFound();
                }

                return Page();
            }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Profesores == null)
            {
                return NotFound();
            }

            var profesorborrar = await _contexto.Profesores.FindAsync(Profesores.Id);

            if (profesorborrar != null)
            {
                _contexto.Profesores.Remove(profesorborrar);
                await _contexto.SaveChangesAsync(); 
            }

            return RedirectToPage("index");
        }

    }
    }
