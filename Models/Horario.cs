using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoWeb.Models
{
    public class Horario
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey("Profesor")]
        public int Id_Profesor { get; set; }
        public Profesores Profesor { get; set; }

        [Required]
        [ForeignKey("Asignatura")]
        public int Id_Asignatura { get; set; }
        public Asignatura Asignatura { get; set; }

        [Required]
        [ForeignKey("Grupo")]
        public int Id_Grupo { get; set; }
        public Grupo Grupo { get; set; }

        [Required]
        public string DiaSemana { get; set; }

        [Required]
        public TimeSpan HoraInicio { get; set; }

        [Required]
        public TimeSpan HoraFin { get; set; }

        public string Aula { get; set; }
    }
}
