using ProyectoWeb.Models;
using System.Text.RegularExpressions;

namespace ProyectoWeb.Models
{
    public class EstudianteGrupo
    {
        public int Id { get; set; }   

        public int EstudianteId { get; set; }
        public Estudiante Estudiante { get; set; }

        public int GrupoId { get; set; }
        public Grupo Grupos { get; set; }
    }


}
