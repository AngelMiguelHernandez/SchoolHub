using System.ComponentModel.DataAnnotations;

namespace ProyectoWeb.Models
{
    public class Grupo
    {
        [Key]
        public int Id { get; set; }

        [Required]

        public string Nombre { get; set; }
        public ICollection<EstudianteGrupo> EstudiantesGrupos { get; set; } = new List<EstudianteGrupo>();

    }
}
