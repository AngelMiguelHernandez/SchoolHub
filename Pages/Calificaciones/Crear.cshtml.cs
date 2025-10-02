using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProyectoWeb.Datos;
using ProyectoWeb.Models;
using System.Threading.Tasks;

namespace ProyectoWeb.Pages.Calificaciones
{
    public class CreateModel : PageModel
    {
        private readonly Contexto _context;

        public CreateModel(Contexto context)
        {
            _context = context;
        }

        [BindProperty]
        public Calificacion Calificacionn { get; set; }

        public SelectList EstudiantesSelect { get; set; }
        public SelectList AsignaturasSelect { get; set; }

        // 🔹 Llenar SelectLists
        private void CargarSelectLists()
        {
            EstudiantesSelect = new SelectList(_context.Estudiantes, "Id", "Nombre", Calificacionn?.ID_Estudiante);
            AsignaturasSelect = new SelectList(_context.Asignaturas, "IdZ", "Nombre", Calificacionn?.ID_Asignatura);
        }

        public void OnGet()
        {
            CargarSelectLists();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                // ⚠️ Muy importante: volver a cargar los SelectLists si hay errores
                CargarSelectLists();
                return Page();
            }

            _context.Calificaciones.Add(Calificacionn);
            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }
    }
}
