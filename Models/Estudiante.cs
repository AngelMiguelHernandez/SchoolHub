namespace ProyectoWeb.Models;
using System.ComponentModel.DataAnnotations;
  public class Estudiante
    {
        [Key]
        public int Id { get; set; }
    [Required(ErrorMessage ="El campo es obligatorio")]
        public string Nombre { get; set; }
    [Required(ErrorMessage = "El campo es obligatorio")]
    public string Apellido { get; set; }
    [Required(ErrorMessage = "El campo es obligatorio")]
    public DateTime FechaNacimiento { get; set; }
    [Required(ErrorMessage = "El campo es obligatorio")]
    public string Telefono { get; set; }
    [Required(ErrorMessage = "El campo es obligatorio")]
    public string Genero { get; set; }
    [Required(ErrorMessage = "El campo es obligatorio")]
    public DateTime FechaInscripcion { get; set; }
    public string Grado { get; set; }

    public ICollection<EstudianteGrupo> EstudiantesGrupos { get; set; } = new List<EstudianteGrupo>();

    public ICollection<Calificacion> Calificaciones { get; set; }

}



