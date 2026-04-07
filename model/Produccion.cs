using System.ComponentModel.DataAnnotations;

namespace tarea8.model
{
    public class Produccion
    {
        [Key]
       
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string SectorId { get; set; }
        public double Tamaño { get; set; }
        public string UnidadMedidaId { get; set; }
        public string TipoProduccion { get; set; } 
        public string Estado { get; set; }
        public int RubroId { get; set; }
        public int GranjaId { get; set; }

    }
}
