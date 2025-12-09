using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinalRadio.Domain
{
    public class BloqueMusical
    {
        public int Id { get; set; }

        
        // Programa al que pertenece el bloque.
        public int ProgramaRadioId { get; set; }
        public ProgramaRadio? ProgramaRadio { get; set; }

       
        // Fecha concreta del bloque (solo fecha, sin hora).
       public DateTime Fecha { get; set; }

        
        // Colección ordenada de canciones dentro del bloque.        
        public ICollection<BloqueCancion> BloqueCanciones { get; set; } = new List<BloqueCancion>();

        
        // Reacciones asociadas a este bloque (si la reacción se registra por bloque).
        public ICollection<ReaccionAudiencia> Reacciones { get; set; } = new List<ReaccionAudiencia>();
    }
}
