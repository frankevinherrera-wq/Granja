using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using tarea8.model;

namespace tarea8.Data
{
    public class tarea8Context : DbContext
    {
        public tarea8Context (DbContextOptions<tarea8Context> options)
            : base(options)
        {
        }

        public DbSet<tarea8.model.Produccion> Produccion { get; set; } = default!;
        public DbSet<tarea8.model.Granja> Granja { get; set; } = default!;
        public DbSet<Personal> Personales { get; set; }
        public DbSet<Insumo> Insumos { get; set; }
        public DbSet<Incidencia> Incidencias { get; set; }
        public DbSet<tarea8.model.ActividadDiaria> ActividadDiaria { get; set; } = default!;
        public DbSet<tarea8.model.Rubro> Rubro { get; set; } = default!;
        public DbSet<tarea8.model.Sector> Sector { get; set; } = default!;
        public DbSet<tarea8.model.UnidadMedida> UnidadMedida { get; set; } = default!;
    }
}
