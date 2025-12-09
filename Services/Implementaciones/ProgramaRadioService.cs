using ProyectoFinalRadio.Domain;
using ProyectoFinalRadio.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinalRadio.Services.Implementaciones
{
    public class ProgramaRadioService : IProgramaRadioService
    {
        private readonly List<ProgramaRadio> _programas;
        private int _nextId = 1;

        public ProgramaRadioService(List<ProgramaRadio> programas)
        {
            _programas = programas;
            if (_programas.Count > 0)
            {
                _nextId = _programas.Max(p => p.Id) + 1;
            }
        }

        public ProgramaRadio Crear(ProgramaRadio programa)
        {
            Validar(programa);

            programa.Id = _nextId++;
            _programas.Add(programa);

            return programa;
        }

        public ProgramaRadio ObtenerPorId(int id)
        {
            var p = _programas.FirstOrDefault(x => x.Id == id);
            if (p == null)
                throw new Exception($"No existe un programa de radio con Id {id}.");

            return p;
        }

        public IEnumerable<ProgramaRadio> ObtenerTodos()
        {
            return _programas.ToList();
        }

        public void Actualizar(ProgramaRadio programa)
        {
            Validar(programa);

            var existente = ObtenerPorId(programa.Id);

            existente.Nombre = programa.Nombre;
            existente.HoraInicio = programa.HoraInicio;
            existente.HoraFin = programa.HoraFin;
            existente.DiasEmision = programa.DiasEmision;
            existente.LocutorResponsable = programa.LocutorResponsable;
        }

        public void Eliminar(int id)
        {
            var p = ObtenerPorId(id);
            _programas.Remove(p);
        }

        public bool HorarioEsValido(TimeSpan inicio, TimeSpan fin)
        {
            TimeSpan nocheInicio = new TimeSpan(18, 0, 0);  // 18:00
            TimeSpan madrugadaFin = new TimeSpan(6, 0, 0);  // 06:00

            // Debe iniciar en horario nocturno (18:00–23:59)
            bool inicioEsNocturno = inicio >= nocheInicio;

            // Debe terminar en madrugada (00:00–06:00)
            bool finEsMadrugada = fin <= madrugadaFin;

            // Debe cruzar la medianoche (inicio > fin)
            bool cruzaMedianoche = inicio > fin;

            return inicioEsNocturno && finEsMadrugada && cruzaMedianoche;
        }

        public TimeSpan CalcularDuracion(TimeSpan inicio, TimeSpan fin)
        {
            // Como es un horario nocturno, el fin pertenece al día siguiente
            if (inicio > fin)
                fin = fin.Add(new TimeSpan(24, 0, 0)); // +24 horas

            return fin - inicio;
        }
        private void Validar(ProgramaRadio programa)
        {
            if (string.IsNullOrWhiteSpace(programa.Nombre))
                throw new Exception("El nombre del programa no puede estar vacío.");

            if (!HorarioEsValido(programa.HoraInicio, programa.HoraFin))
                throw new Exception("El horario del programa no es válido.");

            if (programa.DiasEmision == null || !programa.DiasEmision.Any())
                throw new Exception("Debe indicar los días de emisión.");

            if (string.IsNullOrWhiteSpace(programa.LocutorResponsable))
                throw new Exception("Debe indicar el locutor responsable del programa.");
        }
    }
}
