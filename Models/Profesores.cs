using Microsoft.AspNetCore.Http.HttpResults;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Security.Principal;

using System.ComponentModel.DataAnnotations;

namespace ProyectoWeb.Models

{
    public class Profesores
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "El campo es requerido")]
        public string Nombre { get; set; }
        [Required(ErrorMessage = "El campo es requerido")]

        public string Apellido { get; set; }
        [Required(ErrorMessage = "El campo es requerido")]

        public string Cedula { get; set; }
        [Required(ErrorMessage = "El campo es requerido")]

        public DateTime FechaNacimiento { get; set; }
        [Required(ErrorMessage = "El campo es requerido")]

        public string Telefono { get; set; }

        public string Correo { get; set; }
        [Required(ErrorMessage = "El campo es requerido")]

        public string Direccion { get; set; }
        [Required(ErrorMessage = "El campo es requerido")]

        public string Genero { get; set; }
        public DateTime FechaIngreso { get; set; }
        [Required(ErrorMessage = "El campo es requerido")]

        public string Especialidad { get; set; }
        [Required(ErrorMessage = "El campo es requerido")]

        public string GradoAsignado { get; set; }

        public ICollection<Asignatura> Asignaturas { get; set; }


    }

}
