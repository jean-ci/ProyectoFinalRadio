using ProyectoFinalRadio.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinalRadio.Services.Interfaces
{
    public interface IProgramaRadioService
    {
        // CRUD
        ProgramaRadio Crear(ProgramaRadio programa);
        ProgramaRadio ObtenerPorId(int id);
        IEnumerable<ProgramaRadio> ObtenerTodos();
        void Actualizar(ProgramaRadio programa);
        void Eliminar(int id);

        // Validaciones
        bool HorarioEsValido(TimeSpan inicio, TimeSpan fin);
        TimeSpan CalcularDuracion(TimeSpan inicio, TimeSpan fin);
    }
}
