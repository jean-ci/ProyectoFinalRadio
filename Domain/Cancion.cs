using ProyectoFinalRadio.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinalRadio.Domain
{
    public class Cancion
    {
        public int Id { get; set; }

        public string Titulo { get; set; } = string.Empty;
        public string Artista { get; set; } = string.Empty;

        public int Anio { get; set; }

        public GeneroMusical Genero { get; set; }

        
        
        // Se coloca el tipo 'time' en SQL Server.
         public TimeSpan Duracion { get; set; }

       
        // Nivel de sufrimiento (1-5).
        public int NivelSufrimiento { get; set; }

        // Navegación opcional: canciones usadas en bloques
        public ICollection<BloqueCancion> BloquesCancion { get; set; } = new List<BloqueCancion>();
    }
}
