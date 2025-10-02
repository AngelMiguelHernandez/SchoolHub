using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ProyectoWeb.Datos;
using ProyectoWeb.Models;

namespace ProyectoWeb.Pages.Profesores
{
    public class EditarProfesores : PageModel
    {
        private readonly Contexto _contexto;

        public EditarProfesores(Contexto contexto)
        {
            _contexto = contexto;
        }

        [BindProperty]
        public ProyectoWeb.Models.Profesores Profesores { get; set; }
        public async Task<IActionResult>OnGetAsync(int id)
        {
            Profesores = await _contexto.Profesores.FirstOrDefaultAsync(e => e.Id == id);
            if (Profesores == null) {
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

            Profesores.FechaIngreso = DateTime.Now;
            _contexto.Attach(Profesores).State = EntityState.Modified;

            try
            {
                await _contexto.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EstudianteExiste(Profesores.Id))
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
            return _contexto.Profesores.Any(e => e.Id == id);
        }


    }
}
