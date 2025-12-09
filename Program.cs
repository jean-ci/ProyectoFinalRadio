using ProyectoFinalRadio.DataSql;
using ProyectoFinalRadio.Domain;
using ProyectoFinalRadio.Services.Implementaciones;
using ProyectoFinalRadio.Services.Interfaces;
using ProyectoFinalRadio.Presentacion;
using ProyectoFinalRadio.Services.Interfaces;
using System;
using System.Windows.Forms;

namespace ProyectoFinalRadio.Presentation
{
    internal static class Program
    {

        public static List<Cancion> Canciones = new();
        public static List<BloqueMusical> Bloques = new();
        public static List<BloqueCancion> BloqueCanciones = new();
        public static List<ReaccionAudiencia> Reacciones = new();
        public static List<ProgramaRadio> Programas = new();

        public static AdoNetReportesService ReportesSqlService = null!;
        public static ICancionService CancionService = null!;
        public static IProgramaRadioService ProgramaRadioService = null!;
        public static IBloqueMusicalService BloqueMusicalService = null!;
        public static IBloqueCancionService BloqueCancionService = null!;
        public static IReaccionAudienciaService ReaccionAudienciaService = null!;
        public static IReportesService ReportesLINQService = null!;

        [STAThread]
        static void Main()
        {
            // Inicializar servicios
            CancionService = new AdoNetCancionService();
            ProgramaRadioService = new AdoNetProgramaRadioService();
            BloqueMusicalService = new AdoNetBloqueMusicalService();
            BloqueCancionService = new AdoNetBloqueCancionService();
            ReaccionAudienciaService = new AdoNetReaccionAudienciaService();
            ReportesSqlService = new AdoNetReportesService();

            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }

    }
}
