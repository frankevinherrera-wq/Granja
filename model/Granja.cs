using System.ComponentModel.DataAnnotations;

namespace tarea8.model
{
    public class Granja
    {
      
        [Key]
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Ubicacion { get; set; } 
        public string Propietario { get; set; }
        public string Telefono { get; set; } 
        public string Tamaño { get; set;  }
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
        public int RubroId { get; set; } 

    }
}
