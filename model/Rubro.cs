using System.ComponentModel.DataAnnotations;

namespace tarea8.model
{
    public class Rubro
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del rubro es obligatorio")]
        [StringLength(100)]
        public string Nombre { get; set; }

        [StringLength(250)]
        public string Descripcion { get; set; } 
        public bool Activo { get; set; } = true;

       
    }
}

