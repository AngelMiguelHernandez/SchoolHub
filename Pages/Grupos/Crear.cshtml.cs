using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProyectoWeb.Datos;

namespace ProyectoWeb.Pages.Grupos
{
    public class CrearGrupo : PageModel
    {
        private readonly Contexto _contexto;

        public CrearGrupo(Contexto contexto)
        {
            _contexto = contexto;
        }

        [BindProperty]
        public ProyectoWeb.Models.Grupo Grupos { get; set; }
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


            _contexto.Grupos.Add(Grupos);
            await _contexto.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
