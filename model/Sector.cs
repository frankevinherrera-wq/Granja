using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace tarea8.model
{
    public class Sector
    {
        [Key]
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Superficie { get; set;  }   
        public int PersonalId { get; set; }
        public int RubroId { get; set; }
        public int GranjaId { get; set; }
    }
}
