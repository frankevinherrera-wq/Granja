using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace tarea8.model
{
    public class Incidencia
    {
        [Key]
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;
        public string Categoria { get; set; } 
        public string Prioridad { get; set; } = "Alta";
        
        public string Estado { get; set; } = "Reportado";
        public int SectorId { get; set; }
        public int PersonalId { get; set; }
        public int GranjaId { get; set; }
       
    }
}
