using ProyectoFinalRadio.Domain;
using ProyectoFinalRadio.Domain.Enums;
using ProyectoFinalRadio.Presentation;
using ProyectoFinalRadio.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinalRadio.Services.Implementaciones
{

    public class ReportesLINQService : IReportesService
    {
        private readonly List<Cancion> _canciones;
        private readonly List<BloqueMusical> _bloques;
        private readonly List<BloqueCancion> _bloqueCanciones;
        private readonly List<ReaccionAudiencia> _reacciones;

        public ReportesLINQService(
            List<Cancion> canciones,
            List<BloqueMusical> bloques,
            List<BloqueCancion> bloqueCanciones,
            List<ReaccionAudiencia> reacciones)
        {
            _canciones = canciones;
            _bloques = bloques;
            _bloqueCanciones = bloqueCanciones;
            _reacciones = reacciones;
        }

        // Rating promedio por programa
        public List<object> GetPromedioRatingPorPrograma()
        {
            var query =
                from p in _bloques.Select(b => b.ProgramaRadioId).Distinct()
                join prog in _bloques.GroupBy(b => b.ProgramaRadioId)
                                     .Select(g => new { ProgramaId = g.Key })
                on p equals prog.ProgramaId
                select new
                {
                    Programa = Program.ProgramaRadioService.ObtenerPorId(p)?.Nombre ?? "Desconocido",
                    PromedioRating =
                        _reacciones
                        .Where(r => _bloques.Where(b => b.ProgramaRadioId == p)
                                            .Select(b => b.Id)
                                            .Contains(r.BloqueMusicalId))
                        .Select(r => r.Rating)
                        .DefaultIfEmpty(0)
                        .Average()
                };

            return query.ToList<object>();
        }

        //Canciones más populares (más reacciones)
        public List<object> GetCancionesPopulares()
        {
            var query =
                _reacciones
                .Where(r => r.CancionId != null)
                .GroupBy(r => r.CancionId)
                .Select(g => new
                {
                    Cancion = _canciones.FirstOrDefault(c => c.Id == g.Key)?.Titulo ?? "Desconocida",
                    Popularidad = g.Count()
                })
                .OrderByDescending(x => x.Popularidad);

            return query.ToList<object>();
        }

        //Actividad del público por día
        public List<object> GetActividadPorDia()
        {
            var query =
                _reacciones
                .GroupBy(r => r.FechaHora.Date)
                .Select(g => new
                {
                    Fecha = g.Key.ToShortDateString(),
                    Actividad = g.Count()
                })
                .OrderBy(x => x.Fecha);

            return query.ToList<object>();
        }


        // TOP 5 canciones del último mes
        public IEnumerable<Cancion> Top5CancionesUltimoMes()
        {
            DateTime limite = DateTime.Now.AddMonths(-1);

            var resultado =
                _bloques
                .Where(b => b.Fecha >= limite)
                .Join(
                    _bloqueCanciones,
                    bloque => bloque.Id,
                    bc => bc.BloqueMusicalId,
                    (bloque, bc) => bc.CancionId
                )
                .GroupBy(id => id)
                .Select(g => new { CancionId = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(5)
                .Select(x => _canciones.First(c => c.Id == x.CancionId));

            return resultado;
        }

        // Canciones por tipo de reacción
        public IEnumerable<Cancion> CancionesPorReaccion(TipoReaccion tipo)
        {
            var cancionesIds = _reacciones
                .Where(r => r.TipoReaccion == tipo && r.CancionId != null)
                .GroupBy(r => r.CancionId)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key!.Value);

            return cancionesIds.Select(id => _canciones.First(c => c.Id == id));
        }

        // Ratings
        public double PromedioRatingPrograma(int programaId)
        {
            var bloques = _bloques.Where(b => b.ProgramaRadioId == programaId)
                                  .Select(b => b.Id);

            var ratings = _reacciones
                .Where(r => bloques.Contains(r.BloqueMusicalId))
                .Select(r => r.Rating);

            return ratings.Any() ? ratings.Average() : 0;
        }

        public double PromedioRatingPorGenero(GeneroMusical genero)
        {
            var ids = _canciones
                .Where(c => c.Genero == genero)
                .Select(c => c.Id);

            var ratings = _reacciones
                .Where(r => r.CancionId != null && ids.Contains(r.CancionId.Value))
                .Select(r => r.Rating);

            return ratings.Any() ? ratings.Average() : 0;
        }

        public double PromedioRatingPorArtista(string artista)
        {
            artista = artista.Trim().ToLower();

            var ids = _canciones
                .Where(c => c.Artista.ToLower() == artista)
                .Select(c => c.Id);

            var ratings = _reacciones
                .Where(r => r.CancionId != null && ids.Contains(r.CancionId.Value))
                .Select(r => r.Rating);

            return ratings.Any() ? ratings.Average() : 0;
        }

        // Índice de sufrimiento
        public double ObtenerIndiceSufrimientoPrograma(int programaId)
        {
            var bloquesIds = _bloques.Where(b => b.ProgramaRadioId == programaId)
                                     .Select(b => b.Id);

            var reacciones = _reacciones
                .Where(r => bloquesIds.Contains(r.BloqueMusicalId) && r.CancionId != null)
                .ToList();

            if (!reacciones.Any())
                return 0;

            var valores = reacciones.Select(r =>
            {
                var cancion = _canciones.First(c => c.Id == r.CancionId.Value);
                return cancion.NivelSufrimiento * r.Rating;
            });

            return valores.Average();
        }

        // Verificación de duración
        public bool ExcederiaDuracion(int bloqueId, int cancionId, TimeSpan limite)
        {
            var bloque = _bloques.FirstOrDefault(b => b.Id == bloqueId)
                ?? throw new Exception("El bloque no existe.");

            var cancion = _canciones.FirstOrDefault(c => c.Id == cancionId)
                ?? throw new Exception("La canción no existe.");

            long totalTicks = _bloqueCanciones
                .Where(bc => bc.BloqueMusicalId == bloqueId)
                .Sum(bc => bc.Cancion!.Duracion.Ticks);

            long newTotal = totalTicks + cancion.Duracion.Ticks;

            return TimeSpan.FromTicks(newTotal) > limite;
        }
    }



}
