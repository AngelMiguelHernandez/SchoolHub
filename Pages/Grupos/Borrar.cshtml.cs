using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProyectoWeb.Datos;
using Microsoft.EntityFrameworkCore;

namespace ProyectoWeb.Pages.Grupos
{
    public class BorrarGrupo : PageModel
    {
            private readonly Contexto _contexto;

            public BorrarGrupo(Contexto contexto)
            {
                _contexto = contexto;
            }

            [BindProperty]
            public ProyectoWeb.Models.Grupo Grupos { get; set; }
            public async Task<IActionResult> OnGetAsync(int id)
            {
                Grupos = await _contexto.Grupos.FirstOrDefaultAsync(e => e.Id == id);
                if (Grupos == null)
                {
                    return NotFound();
                }

                return Page();
            }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Grupos == null)
            {
                return NotFound();
            }

            var grupoborrar = await _contexto.Grupos.FindAsync(Grupos.Id);

            if (grupoborrar != null)
            {
                _contexto.Grupos.Remove(grupoborrar);
                await _contexto.SaveChangesAsync(); 
            }

            return RedirectToPage("index");
        }

    }
    }
