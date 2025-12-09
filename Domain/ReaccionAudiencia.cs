using ProyectoFinalRadio.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinalRadio.Domain
{
    public class ReaccionAudiencia
    {
        public int Id { get; set; }
        public int BloqueMusicalId { get; set; }
        public BloqueMusical? BloqueMusical { get; set; }       
        public int? CancionId { get; set; }
        public Cancion? Cancion { get; set; }

        public int NumeroMensajes { get; set; }

        public TipoReaccion TipoReaccion { get; set; }

        public int Rating { get; set; }

        public DateTime FechaHora { get; set; }
    }
}
