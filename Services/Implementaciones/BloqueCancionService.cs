using ProyectoFinalRadio.Domain;
using ProyectoFinalRadio.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinalRadio.Services.Implementaciones
{
    public class BloqueCancionService : IBloqueCancionService
    {
        private readonly List<BloqueMusical> _bloques;
        private readonly List<Cancion> _canciones;
        private readonly List<BloqueCancion> _bloqueCanciones;

        public BloqueCancionService(
            List<BloqueMusical> bloques,
            List<Cancion> canciones,
            List<BloqueCancion> bloqueCanciones)
        {
            _bloques = bloques;
            _canciones = canciones;
            _bloqueCanciones = bloqueCanciones;
        }

    
        //  A G R E G A R   C A N C I O N
      
        public void AgregarCancion(int bloqueId, int cancionId)
        {
            if (!_bloques.Any(b => b.Id == bloqueId))
                throw new Exception("El bloque no existe.");

            if (!_canciones.Any(c => c.Id == cancionId))
                throw new Exception("La canción no existe.");

            if (_bloqueCanciones.Any(bc => bc.BloqueMusicalId == bloqueId && bc.CancionId == cancionId))
                throw new Exception("La canción ya está en el bloque.");

            _bloqueCanciones.Add(new BloqueCancion
            {
                BloqueMusicalId = bloqueId,
                CancionId = cancionId
            });
        }

        //  Q U I T A R   C A N C I O N
       
        public void QuitarCancion(int bloqueId, int cancionId)
        {
            var item = _bloqueCanciones.FirstOrDefault(
                bc => bc.BloqueMusicalId == bloqueId && bc.CancionId == cancionId);

            if (item != null)
                _bloqueCanciones.Remove(item);
        }


        //  O B T E N E R   C A N C I O N E S   D E L   B L O Q U E

        public IEnumerable<BloqueCancion> ObtenerPorBloque(int bloqueId)
        {
            return _bloqueCanciones
                .Where(bc => bc.BloqueMusicalId == bloqueId)
                .ToList();
        }

        //  D U R A C I Ó N    T O T A L
 
        public TimeSpan ObtenerDuracionTotal(int bloqueId)
        {
            long ticks = _bloqueCanciones
                .Where(bc => bc.BloqueMusicalId == bloqueId)
                .Sum(bc =>
                {
                    var cancion = _canciones.First(c => c.Id == bc.CancionId);
                    return cancion.Duracion.Ticks;
                });

            return TimeSpan.FromTicks(ticks);
        }

        //  V E R I F I C A R   M Á X I M O   D E   D U R A C I Ó N

        public bool BloqueNoExcedeDuracion(int bloqueId, TimeSpan duracionMaxima)
        {
            return ObtenerDuracionTotal(bloqueId) <= duracionMaxima;
        }
    }
}
