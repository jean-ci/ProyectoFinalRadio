using ProyectoFinalRadio.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProyectoFinalRadio.Services.Interfaces;
using ProyectoFinalRadio.Domain.Enums;

namespace ProyectoFinalRadio.Services.Implementaciones
{
    public class CancionService : ICancionService
    {
        private readonly List<Cancion> _canciones;
        private int _nextId = 1;


        public CancionService(List<Cancion> canciones)
        {
            _canciones = canciones;
            if (_canciones.Count > 0)
            {
                _nextId = _canciones.Max(c => c.Id) + 1;
            }
        }

        public Cancion Crear(Cancion cancion)
        {
            Validar(cancion);

            cancion.Id = _nextId++;
            _canciones.Add(cancion);

            return cancion;
        }

        public Cancion ObtenerPorId(int id)
        {
            var c = _canciones.FirstOrDefault(x => x.Id == id);
            if (c == null)
                throw new Exception($"No existe una canción con Id {id}.");

            return c;
        }

        public IEnumerable<Cancion> ObtenerTodas()
        {
            return _canciones.ToList();
        }

        public void Actualizar(Cancion cancion)
        {
            Validar(cancion);

            var existente = ObtenerPorId(cancion.Id);

            existente.Titulo = cancion.Titulo;
            existente.Artista = cancion.Artista;
            existente.Anio = cancion.Anio;
            existente.Genero = cancion.Genero;
            existente.Duracion = cancion.Duracion;
            existente.NivelSufrimiento = cancion.NivelSufrimiento;
        }

        public void Eliminar(int id)
        {
            var c = ObtenerPorId(id);
            _canciones.Remove(c);
        }

        public IEnumerable<Cancion> BuscarPorArtista(string artista)
        {
            artista = artista.Trim().ToLower();
            return _canciones
                .Where(c => c.Artista.ToLower().Contains(artista))
                .ToList();
        }

        public IEnumerable<Cancion> BuscarPorGenero(GeneroMusical genero)
        {
            return _canciones
                .Where(c => c.Genero == genero)
                .ToList();
        }

        private void Validar(Cancion c)
        {
            if (string.IsNullOrWhiteSpace(c.Titulo))
                throw new Exception("El título no puede estar vacío.");

            if (string.IsNullOrWhiteSpace(c.Artista))
                throw new Exception("El artista no puede estar vacío.");

            if (c.Anio < 1900 || c.Anio > DateTime.Now.Year)
                throw new Exception("El año de la canción no es válido.");

            if (c.NivelSufrimiento < 1 || c.NivelSufrimiento > 5)
                throw new Exception("El nivel de sufrimiento debe estar entre 1 y 5.");

            if (c.Duracion.TotalSeconds <= 0)
                throw new Exception("La duración debe ser mayor a cero.");
        }
    }
}
