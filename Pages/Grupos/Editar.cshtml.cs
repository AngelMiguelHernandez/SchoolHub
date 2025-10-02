using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ProyectoWeb.Datos;

namespace ProyectoWeb.Pages.Grupos
{
    public class EditarGrupos : PageModel
    {
        private readonly Contexto _contexto;

        public EditarGrupos(Contexto contexto)
        {
            _contexto = contexto;
        }

        [BindProperty]
        public ProyectoWeb.Models.Grupo Grupos { get; set; }
        public async Task<IActionResult>OnGetAsync(int id)
        {
            Grupos = await _contexto.Grupos.FirstOrDefaultAsync(e => e.Id == id);
            if (Grupos == null) {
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

            _contexto.Attach(Grupos).State = EntityState.Modified;

            try
            {
                await _contexto.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!GrupoExistente(Grupos.Id))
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

            private bool GrupoExistente(int id)
        {
            return _contexto.Grupos.Any(e => e.Id == id);
        }


    }
}
