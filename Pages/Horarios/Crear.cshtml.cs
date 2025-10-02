using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProyectoWeb.Datos;
using ProyectoWeb.Models;

namespace ProyectoWeb.Pages.Horarios
{
    public class CreateModel : PageModel
    {
        private readonly Contexto _context;

        public CreateModel(Contexto context)
        {
            _context = context;
        }

        [BindProperty]
        public Horario Horario { get; set; }

        public SelectList Profesores { get; set; }
        public SelectList Asignaturas { get; set; }
        public SelectList Grupos { get; set; }

        public void OnGet()
        {
            Profesores = new SelectList(_context.Profesores.ToList(), "Id", "Nombre");
            Asignaturas = new SelectList(_context.Asignaturas.ToList(), "Id", "Nombre");
            Grupos = new SelectList(_context.Grupos.ToList(), "Id", "Nombre");
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Horarios.Add(Horario);
            _context.SaveChanges();
            return RedirectToPage("./Index");
        }
    }
}
