using ProyectoFinalRadio.Domain;
using ProyectoFinalRadio.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinalRadio.Services.Implementaciones
{
    public class BloqueMusicalService : IBloqueMusicalService
    {
        private readonly List<BloqueMusical> _bloques;
        private readonly List<ProgramaRadio> _programas;
        private int _nextId = 1;

        public BloqueMusicalService(List<BloqueMusical> bloques, List<ProgramaRadio> programas)
        {
            _bloques = bloques;
            _programas = programas;
        }

        //----------------------------------------------PROCESOS CRUD-----------------------------------------//
        public BloqueMusical Crear(BloqueMusical bloque)
        {
            Validar(bloque);

            bloque.Id = _nextId++;
            _bloques.Add(bloque);

            return bloque;
        }

        public BloqueMusical ObtenerPorId(int id)
        {
            var b = _bloques.FirstOrDefault(x => x.Id == id);
            if (b == null)
                throw new Exception($"No existe un bloque musical con Id {id}.");

            return b;
        }

        public IEnumerable<BloqueMusical> ObtenerTodos()
        {
            return _bloques.ToList();
        }

        public void Actualizar(BloqueMusical bloque)
        {
            Validar(bloque);

            var existente = ObtenerPorId(bloque.Id);

            existente.ProgramaRadioId = bloque.ProgramaRadioId;
            existente.Fecha = bloque.Fecha;
        }

        public void Eliminar(int id)
        {
            var b = ObtenerPorId(id);
            _bloques.Remove(b);
        }
        //----------------------------------------------------------------------------------------//

        

        public IEnumerable<BloqueMusical> ObtenerPorPrograma(int programaId)
        {
            return _bloques
                .Where(b => b.ProgramaRadioId == programaId)
                .OrderBy(b => b.Fecha)
                .ToList();
        }

        public IEnumerable<BloqueMusical> ObtenerPorFecha(DateTime fecha)
        {
            return _bloques
                .Where(b => b.Fecha.Date == fecha.Date)
                .OrderBy(b => b.ProgramaRadioId)
                .ToList();
        }

        //------------------------------DURACION DE UN BLOQUE-------------------------------------//
        public TimeSpan ObtenerDuracionTotal(int bloqueId)
        {
            var bloque = ObtenerPorId(bloqueId);

            long totalTicks = bloque.BloqueCanciones?
                .Sum(bc => bc.Cancion!.Duracion.Ticks) ?? 0;

            return TimeSpan.FromTicks(totalTicks);
        }
        //----------------------------------------------------------------------------------------//

        //---------------------------------CONTROL DE EXCEPCIONES---------------------------------//
        private void Validar(BloqueMusical bloque)
        {
            // Verificar programa asociado
            var programa = _programas.FirstOrDefault(p => p.Id == bloque.ProgramaRadioId);
            if (programa == null)
                throw new Exception("El bloque debe pertenecer a un programa existente.");

            // Fecha no puede estar vacía
            if (bloque.Fecha == default)
                throw new Exception("Debe indicar la fecha del bloque.");

            // No repetir bloques dentro de una misma fecha para un mismo programa
            if (_bloques.Any(b =>
                b.ProgramaRadioId == bloque.ProgramaRadioId &&
                b.Fecha.Date == bloque.Fecha.Date &&
                b.Id != bloque.Id))
            {
                throw new Exception("Ya existe un bloque para este programa en esa fecha.");
            }
        }
        //----------------------------------------------------------------------------------------//
    }
}
