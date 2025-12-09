using ProyectoFinalRadio.Domain;
using ProyectoFinalRadio.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinalRadio.Services.Interfaces
{
    public interface IReportesService
    {
        IEnumerable<Cancion> Top5CancionesUltimoMes();
        IEnumerable<Cancion> CancionesPorReaccion(TipoReaccion tipo);
        double PromedioRatingPrograma(int programaId);
        double PromedioRatingPorGenero(GeneroMusical genero);
        double PromedioRatingPorArtista(string artista);

        // Reporte 1 — Promedio de rating por programa
        List<object> GetPromedioRatingPorPrograma();

        // Reporte 2 — Canciones más populares
        List<object> GetCancionesPopulares();

        // Reporte 3 — Actividad del público por día
        List<object> GetActividadPorDia();

        // Índice de sufrimiento del programa:
        // Combina reacciones + nivel de sufrimiento de canciones
        double ObtenerIndiceSufrimientoPrograma(int programaId);

        // Para saber si un bloque excede tiempo al agregar una canción
        bool ExcederiaDuracion(int bloqueId, int cancionId, TimeSpan limite);
    }
}
