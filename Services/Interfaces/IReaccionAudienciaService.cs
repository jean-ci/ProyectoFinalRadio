using ProyectoFinalRadio.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinalRadio.Services.Interfaces
{
    public interface IReaccionAudienciaService
    {
        // Registrar reacción
        ReaccionAudiencia Crear(ReaccionAudiencia reaccion);

        ReaccionAudiencia? ObtenerPorId(int id);
        List<ReaccionAudiencia> ObtenerTodas();

        IEnumerable<ReaccionAudiencia> ObtenerPorBloque(int bloqueId);
        IEnumerable<ReaccionAudiencia> ObtenerPorCancion(int cancionId);

        void Actualizar(ReaccionAudiencia reaccion);
        void Eliminar(int id);
        // Estadísticas
        //double ObtenerRatingPromedioDePrograma(int programaId);
        //double ObtenerRatingPromedioPorGenero(GeneroMusical genero);
        //double ObtenerRatingPromedioPorArtista(string artista);
    }
}
