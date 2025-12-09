using ProyectoFinalRadio.Domain;
using ProyectoFinalRadio.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinalRadio.Services.Interfaces
{
    public interface ICancionService
    {
        // CRUD básico
        Cancion Crear(Cancion cancion);
        Cancion ObtenerPorId(int id);
        IEnumerable<Cancion> ObtenerTodas();
        void Actualizar(Cancion cancion);
        void Eliminar(int id);

        // Reglas adicionales (si se necesitan más adelante)
        IEnumerable<Cancion> BuscarPorArtista(string artista);
        IEnumerable<Cancion> BuscarPorGenero(GeneroMusical genero);
    }
}
