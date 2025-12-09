using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinalRadio.Domain
{
    public class ProgramaRadio
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
        public List<string> DiasEmision { get; set; } = new();
        
        public string LocutorResponsable { get; set; } = string.Empty;

        // Navegación por bloques
        public ICollection<BloqueMusical> Bloques { get; set; } = new List<BloqueMusical>();
    }
}
