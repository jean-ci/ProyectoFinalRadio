using ProyectoFinalRadio.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinalRadio.Services.Interfaces
{
    public interface IBloqueCancionService
    {
       
            void AgregarCancion(int bloqueId, int cancionId);
            void QuitarCancion(int bloqueId, int cancionId);

            IEnumerable<BloqueCancion> ObtenerPorBloque(int bloqueId);

            TimeSpan ObtenerDuracionTotal(int bloqueId);

            bool BloqueNoExcedeDuracion(int bloqueId, TimeSpan duracionMaxima);
        

    }
}
