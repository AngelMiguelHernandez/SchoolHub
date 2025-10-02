using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoWeb.Models
{
    public class Calificacion
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [ForeignKey("Estudiante")]
        public int ID_Estudiante { get; set; }

        [Required]
        [ForeignKey("Asignatura")]
        public int ID_Asignatura { get; set; }

        [Required(ErrorMessage = "La nota es obligatoria")]
        [Column(TypeName = "decimal(5,2)")]
        public decimal Nota { get; set; }

        [Required(ErrorMessage = "El periodo es obligatorio")]
        [StringLength(50)]
        public string Periodo { get; set; }

        // Relaciones con otras tablas
        public Estudiante Estudiante { get; set; }
        public Asignatura Asignatura { get; set; }
    }
}
