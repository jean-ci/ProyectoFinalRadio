using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;
using ProyectoFinalRadio.Domain;
using ProyectoFinalRadio.Services.Interfaces;


namespace ProyectoFinalRadio.DataSql
{
    public class AdoNetProgramaRadioService : IProgramaRadioService
    {
        private readonly string _connString;

        public AdoNetProgramaRadioService()
        {
            _connString = ConfigurationManager.ConnectionStrings["Estacion_Radio"]!.ConnectionString;
        }

        // ---------- MAPEO ----------
        private static ProgramaRadio MapPrograma(IDataRecord r)
        {
            var diasStr = (string)r["DiasEmision"];
            var dias = new List<string>();
            if (!string.IsNullOrWhiteSpace(diasStr))
                dias.AddRange(diasStr.Split(';'));

            return new ProgramaRadio
            {
                Id = (int)r["Id"],
                Nombre = (string)r["Nombre"],
                HoraInicio = (TimeSpan)r["HoraInicio"],
                HoraFin = (TimeSpan)r["HoraFin"],
                DiasEmision = dias,
                LocutorResponsable = (string)r["LocutorResponsable"]
            };
        }

        private static string DiasToString(List<string> dias)
            => string.Join(";", dias ?? new List<string>());

        // ---------- CRUD ----------
        public ProgramaRadio Crear(ProgramaRadio programa)
        {
            Validar(programa);

            using var conn = new SqlConnection(_connString);
            using var cmd = new SqlCommand(@"
                INSERT INTO ProgramaRadio
                    (Nombre, HoraInicio, HoraFin, DiasEmision, LocutorResponsable)
                VALUES
                    (@Nombre, @HoraInicio, @HoraFin, @DiasEmision, @Locutor);
                SELECT SCOPE_IDENTITY();", conn);

            cmd.Parameters.AddWithValue("@Nombre", programa.Nombre);
            cmd.Parameters.AddWithValue("@HoraInicio", programa.HoraInicio);
            cmd.Parameters.AddWithValue("@HoraFin", programa.HoraFin);
            cmd.Parameters.AddWithValue("@DiasEmision", DiasToString(programa.DiasEmision));
            cmd.Parameters.AddWithValue("@Locutor", programa.LocutorResponsable);

            conn.Open();
            var id = Convert.ToInt32(cmd.ExecuteScalar());
            programa.Id = id;
            return programa;
        }

        public ProgramaRadio ObtenerPorId(int id)
        {
            using var conn = new SqlConnection(_connString);
            using var cmd = new SqlCommand(@"
                SELECT Id, Nombre, HoraInicio, HoraFin, DiasEmision, LocutorResponsable
                FROM ProgramaRadio
                WHERE Id = @Id", conn);

            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            using var reader = cmd.ExecuteReader();

            if (!reader.Read())
                throw new Exception($"No existe un programa de radio con Id {id}.");

            return MapPrograma(reader);
        }

        public IEnumerable<ProgramaRadio> ObtenerTodos()
        {
            var lista = new List<ProgramaRadio>();

            using var conn = new SqlConnection(_connString);
            using var cmd = new SqlCommand(@"
                SELECT Id, Nombre, HoraInicio, HoraFin, DiasEmision, LocutorResponsable
                FROM ProgramaRadio", conn);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(MapPrograma(reader));
            }

            return lista;
        }

        public void Actualizar(ProgramaRadio programa)
        {
            Validar(programa);

            using var conn = new SqlConnection(_connString);
            using var cmd = new SqlCommand(@"
                UPDATE ProgramaRadio
                SET Nombre = @Nombre,
                    HoraInicio = @HoraInicio,
                    HoraFin = @HoraFin,
                    DiasEmision = @DiasEmision,
                    LocutorResponsable = @Locutor
                WHERE Id = @Id", conn);

            cmd.Parameters.AddWithValue("@Id", programa.Id);
            cmd.Parameters.AddWithValue("@Nombre", programa.Nombre);
            cmd.Parameters.AddWithValue("@HoraInicio", programa.HoraInicio);
            cmd.Parameters.AddWithValue("@HoraFin", programa.HoraFin);
            cmd.Parameters.AddWithValue("@DiasEmision", DiasToString(programa.DiasEmision));
            cmd.Parameters.AddWithValue("@Locutor", programa.LocutorResponsable);

            conn.Open();
            int filas = cmd.ExecuteNonQuery();
            if (filas == 0)
                throw new Exception("No se actualizó ningún programa.");
        }

        public void Eliminar(int id)
        {
            using var conn = new SqlConnection(_connString);
            using var cmd = new SqlCommand("DELETE FROM ProgramaRadio WHERE Id = @Id", conn);

            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            int filas = cmd.ExecuteNonQuery();
            if (filas == 0)
                throw new Exception("No se eliminó ningún programa.");
        }

        // ---------- VALIDACIONES / LÓGICA ----------
        public bool HorarioEsValido(TimeSpan inicio, TimeSpan fin)
        {
            TimeSpan nocheInicio = new TimeSpan(18, 0, 0);  // 18:00
            TimeSpan madrugadaFin = new TimeSpan(6, 0, 0);  // 06:00

            bool inicioEsNocturno = inicio >= nocheInicio;
            bool finEsMadrugada = fin <= madrugadaFin;
            bool cruzaMedianoche = inicio > fin;

            return inicioEsNocturno && finEsMadrugada && cruzaMedianoche;
        }

        public TimeSpan CalcularDuracion(TimeSpan inicio, TimeSpan fin)
        {
            if (inicio > fin)
                fin = fin.Add(new TimeSpan(24, 0, 0));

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
