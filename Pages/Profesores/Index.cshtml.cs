using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProyectoWeb.Datos;
using ProyectoWeb.Models;

namespace ProyectoWeb.Pages.Profesores
{
    [Authorize]

    public class PrincipalProfesores : PageModel
    {
        private readonly Contexto _contexto;

        public PrincipalProfesores(Contexto contexto)
        {
            _contexto = contexto;
        }

        public IList<ProyectoWeb.Models.Profesores> Profesores { get; set; }
        public async Task OnGet()
        {
            Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
            Response.Headers["Pragma"] = "no-cache";
            Response.Headers["Expires"] = "0";
            Profesores = await _contexto.Profesores.ToListAsync();
        }
    }
}
