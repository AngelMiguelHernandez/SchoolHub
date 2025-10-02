namespace ProyectoWeb.Models
{
    public class Asignatura
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Grado { get; set; }
        public int ProfesorId { get; set; }
        public Profesores Profesor { get; set; }

        public ICollection<Calificacion> Calificaciones { get; set; }


    }
}
