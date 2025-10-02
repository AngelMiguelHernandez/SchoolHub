using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProyectoWeb.Datos;
using ProyectoWeb.Models;

namespace ProyectoWeb.Pages.GrupoEstudiante
{
    public class CreateModel : PageModel
    {
        private readonly Contexto _context;

        public CreateModel(Contexto context)
        {
            _context = context;
        }

        [BindProperty]
        public EstudianteGrupo EstudianteGrupo { get; set; } = new EstudianteGrupo();

        public SelectList ListaEstudiantes { get; set; }
        public SelectList ListaGrupos { get; set; }

        private void CargarListas()
        {
            var estudiantes = _context.Estudiantes?.ToList() ?? new List<Estudiante>();
            var grupos = _context.Grupos?.ToList() ?? new List<Grupo>();

            // 👇 Ojo: usan Id como PK
            ListaEstudiantes = new SelectList(estudiantes, "Id", "Nombre");
            ListaGrupos = new SelectList(grupos, "Id", "Nombre");
        }

        public void OnGet()
        {
            CargarListas();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                CargarListas();
                return Page();
            }

            _context.EstudiantesGrupos.Add(EstudianteGrupo);
            _context.SaveChanges();

            return RedirectToPage("Index");
        }
    }
}
