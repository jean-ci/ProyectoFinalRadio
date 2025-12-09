using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinalRadio.Domain
{
    public class BloqueCancion
    {
        public int Id { get; set; }

        public int BloqueMusicalId { get; set; }
        public BloqueMusical? BloqueMusical { get; set; }

        public int CancionId { get; set; }
        public Cancion? Cancion { get; set; }

       
        // Posición de la canción dentro del bloque (1,2,3,...).
        public int Orden { get; set; }
    }

}
