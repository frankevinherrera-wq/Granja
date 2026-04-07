using System.ComponentModel.DataAnnotations;

namespace tarea8.model
{
    public class Insumo
    {
        [Key]
        public int Id { get; set; }
        public string Nombre { get; set; } 
        public string Categoria { get; set; }
        public double StockActual  { get; set; }
        public string UnidadMedidaId { get; set; }
        public int RubroId { get; set; }
        public int GranjaId { get; set; }
    }
}
