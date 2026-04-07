using System.ComponentModel.DataAnnotations;

namespace tarea8.model
{
    public class Personal
    {
        [Key]
        public int Id { get; set; }
        public string Nombre { get; set; } 
        public string Apellido { get; set; }
        public string CI { get; set; }
        public int edad { get; set; }
        public int telefono { get; set; }
        public string Cargo { get; set; }
        public bool Estado { get; set; } = true;
        public int GranjaId { get; set; } 
    }
}
