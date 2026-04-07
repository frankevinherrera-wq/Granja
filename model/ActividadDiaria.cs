using System.ComponentModel.DataAnnotations;

namespace tarea8.model
{
    public class ActividadDiaria
    {
        [Key]
        public int Id { get; set; }
        public string TipoActividad { get; set; } // Riego, Alimentación, Limpieza
        public DateTime Fecha { get; set; } = DateTime.Now;
        public int PersonalId { get; set; } 
        public int SectorId { get; set; } 
        public int GranjaId { get; set; }
    }
}
