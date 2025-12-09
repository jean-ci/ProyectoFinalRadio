using ProyectoFinalRadio.Domain;
using ProyectoFinalRadio.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinalRadio.Services.Implementaciones
{
    public class ReaccionAudienciaService : IReaccionAudienciaService
    {
        private readonly List<ReaccionAudiencia> _reacciones;
        private readonly List<BloqueMusical> _bloques;
        private readonly List<Cancion> _canciones;
        private int _nextId = 1;

        public ReaccionAudienciaService(
            List<BloqueMusical> bloques,
            List<Cancion> canciones,
            List<ProgramaRadio> programas,
            List<ReaccionAudiencia> reacciones)
        {
            _bloques = bloques;
            _canciones = canciones;
            _reacciones = reacciones;

            if (_reacciones.Count > 0)
                _nextId = _reacciones.Max(r => r.Id) + 1;
        }

        // ======================= CRUD ======================= //

        public ReaccionAudiencia Crear(ReaccionAudiencia r)
        {
            Validar(r);

            r.Id = _nextId++;
            r.FechaHora = DateTime.Now;
            _reacciones.Add(r);

            return r;
        }

        public ReaccionAudiencia? ObtenerPorId(int id)
        {
            return _reacciones.FirstOrDefault(r => r.Id == id);
        }

        public List<ReaccionAudiencia> ObtenerTodas()
        {
            return _reacciones.ToList();
        }

        public void Actualizar(ReaccionAudiencia r)
        {
            Validar(r);

            var existente = ObtenerPorId(r.Id);

            if (existente == null)
                throw new Exception("La reacción no existe.");

            existente.BloqueMusicalId = r.BloqueMusicalId;
            existente.CancionId = r.CancionId;
            existente.Rating = r.Rating;
            existente.NumeroMensajes = r.NumeroMensajes;
            existente.TipoReaccion = r.TipoReaccion;
        }

        public void Eliminar(int id)
        {
            var r = ObtenerPorId(id);
            if (r != null)
                _reacciones.Remove(r);
        }

        // ======================= CONSULTAS ======================= //

        public IEnumerable<ReaccionAudiencia> ObtenerPorBloque(int bloqueId)
        {
            return _reacciones.Where(r => r.BloqueMusicalId == bloqueId);
        }

        public IEnumerable<ReaccionAudiencia> ObtenerPorCancion(int cancionId)
        {
            return _reacciones.Where(r => r.CancionId == cancionId);
        }

        // ======================= VALIDACIONES ======================= //

        private void Validar(ReaccionAudiencia r)
        {
            if (!_bloques.Any(b => b.Id == r.BloqueMusicalId))
                throw new Exception("El bloque asociado no existe.");

            if (r.CancionId != null && !_canciones.Any(c => c.Id == r.CancionId.Value))
                throw new Exception("La canción seleccionada no existe.");

            if (r.Rating < 1 || r.Rating > 5)
                throw new Exception("El rating debe estar entre 1 y 5.");

            if (r.NumeroMensajes < 0)
                throw new Exception("El número de mensajes no puede ser negativo.");
        }
    }
}
