using System.ComponentModel.DataAnnotations;

namespace ProyectoWeb.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El usuario es obligatorio")]
        public string UsuarioNombre {get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        public string ContraseñaHash { get; set; } 
    }
}
