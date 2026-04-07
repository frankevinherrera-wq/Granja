using System.ComponentModel.DataAnnotations;

namespace tarea8.model
{
    public class UnidadMedida
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string NombreMedida { get; set; } 
        [Required]
        public string Sigla { get; set; }
    }
}
