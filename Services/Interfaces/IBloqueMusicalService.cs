using ProyectoFinalRadio.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinalRadio.Services.Interfaces
{
    public interface IBloqueMusicalService
    {
        // CRUD
        BloqueMusical Crear(BloqueMusical bloque);
        BloqueMusical ObtenerPorId(int id);
        IEnumerable<BloqueMusical> ObtenerTodos();
        void Actualizar(BloqueMusical bloque);
        void Eliminar(int id);

        // Consultas específicas
        IEnumerable<BloqueMusical> ObtenerPorPrograma(int programaId);
        IEnumerable<BloqueMusical> ObtenerPorFecha(DateTime fecha);

        // Validación de duración total del bloque
        TimeSpan ObtenerDuracionTotal(int bloqueId);
    }
}
