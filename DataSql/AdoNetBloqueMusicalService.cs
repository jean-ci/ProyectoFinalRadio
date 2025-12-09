using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;
using ProyectoFinalRadio.Domain;
using ProyectoFinalRadio.Services.Interfaces;

namespace ProyectoFinalRadio.DataSql
{
    public class AdoNetBloqueMusicalService : IBloqueMusicalService
    {
        private readonly string _connString;

        public AdoNetBloqueMusicalService()
        {
            _connString = ConfigurationManager.ConnectionStrings["Estacion_Radio"]!.ConnectionString;
        }

        // ---------- MAPEO ----------
        private static BloqueMusical MapBloque(IDataRecord r)
        {
            return new BloqueMusical
            {
                Id = (int)r["Id"],
                ProgramaRadioId = (int)r["ProgramaRadioId"],
                Fecha = (DateTime)r["Fecha"]
            };
        }

        // ---------- CRUD ----------
        public BloqueMusical Crear(BloqueMusical bloque)
        {
            Validar(bloque);

            using var conn = new SqlConnection(_connString);
            using var cmd = new SqlCommand(@"
                INSERT INTO BloqueMusical (ProgramaRadioId, Fecha)
                VALUES (@ProgramaRadioId, @Fecha);
                SELECT SCOPE_IDENTITY();", conn);

            cmd.Parameters.AddWithValue("@ProgramaRadioId", bloque.ProgramaRadioId);
            cmd.Parameters.AddWithValue("@Fecha", bloque.Fecha.Date);

            conn.Open();
            bloque.Id = Convert.ToInt32(cmd.ExecuteScalar());
            return bloque;
        }

        public BloqueMusical ObtenerPorId(int id)
        {
            using var conn = new SqlConnection(_connString);
            using var cmd = new SqlCommand(@"
                SELECT Id, ProgramaRadioId, Fecha
                FROM BloqueMusical
                WHERE Id = @Id", conn);

            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
                throw new Exception($"No existe un bloque musical con Id {id}.");

            return MapBloque(reader);
        }

        public IEnumerable<BloqueMusical> ObtenerTodos()
        {
            var lista = new List<BloqueMusical>();

            using var conn = new SqlConnection(_connString);
            using var cmd = new SqlCommand(@"
                SELECT Id, ProgramaRadioId, Fecha
                FROM BloqueMusical", conn);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(MapBloque(reader));
            }

            return lista;
        }

        public void Actualizar(BloqueMusical bloque)
        {
            Validar(bloque);

            using var conn = new SqlConnection(_connString);
            using var cmd = new SqlCommand(@"
                UPDATE BloqueMusical
                SET ProgramaRadioId = @ProgramaRadioId,
                    Fecha = @Fecha
                WHERE Id = @Id", conn);

            cmd.Parameters.AddWithValue("@Id", bloque.Id);
            cmd.Parameters.AddWithValue("@ProgramaRadioId", bloque.ProgramaRadioId);
            cmd.Parameters.AddWithValue("@Fecha", bloque.Fecha.Date);

            conn.Open();
            int filas = cmd.ExecuteNonQuery();
            if (filas == 0)
                throw new Exception("No se actualizó el bloque.");
        }

        public void Eliminar(int id)
        {
            using var conn = new SqlConnection(_connString);
            using var cmd = new SqlCommand("DELETE FROM BloqueMusical WHERE Id = @Id", conn);

            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            int filas = cmd.ExecuteNonQuery();
            if (filas == 0)
                throw new Exception("No se eliminó el bloque.");
        }

        // ---------- CONSULTAS ----------
        public IEnumerable<BloqueMusical> ObtenerPorPrograma(int programaId)
        {
            var lista = new List<BloqueMusical>();

            using var conn = new SqlConnection(_connString);
            using var cmd = new SqlCommand(@"
                SELECT Id, ProgramaRadioId, Fecha
                FROM BloqueMusical
                WHERE ProgramaRadioId = @ProgramaId
                ORDER BY Fecha", conn);

            cmd.Parameters.AddWithValue("@ProgramaId", programaId);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(MapBloque(reader));
            }

            return lista;
        }

        public IEnumerable<BloqueMusical> ObtenerPorFecha(DateTime fecha)
        {
            var lista = new List<BloqueMusical>();

            using var conn = new SqlConnection(_connString);
            using var cmd = new SqlCommand(@"
                SELECT Id, ProgramaRadioId, Fecha
                FROM BloqueMusical
                WHERE Fecha = @Fecha
                ORDER BY ProgramaRadioId", conn);

            cmd.Parameters.AddWithValue("@Fecha", fecha.Date);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(MapBloque(reader));
            }

            return lista;
        }

        // Duración total usando BloqueCancion + Cancion
        public TimeSpan ObtenerDuracionTotal(int bloqueId)
        {
            using var conn = new SqlConnection(_connString);
            using var cmd = new SqlCommand(@"
                SELECT SUM(C.Duracion) AS Total
                FROM BloqueCancion BC
                INNER JOIN Cancion C ON C.Id = BC.CancionId
                WHERE BC.BloqueMusicalId = @BloqueId", conn);

            cmd.Parameters.AddWithValue("@BloqueId", bloqueId);

            conn.Open();
            var result = cmd.ExecuteScalar();

            if (result == DBNull.Value || result == null)
                return TimeSpan.Zero;

            // SUM(TIME) en SQL devuelve TIME → lo mapeamos a TimeSpan
            return (TimeSpan)result;
        }

        // ---------- VALIDAR ----------
        private void Validar(BloqueMusical bloque)
        {
            if (bloque.Fecha == default)
                throw new Exception("Debe indicar la fecha del bloque.");

            using var conn = new SqlConnection(_connString);
            conn.Open();

            // 1) Verificar que el programa existe
            using (var cmdProg = new SqlCommand(
                "SELECT COUNT(1) FROM ProgramaRadio WHERE Id = @Id", conn))
            {
                cmdProg.Parameters.AddWithValue("@Id", bloque.ProgramaRadioId);
                var count = (int)cmdProg.ExecuteScalar();
                if (count == 0)
                    throw new Exception("El bloque debe pertenecer a un programa existente.");
            }

            // 2) Evitar bloques duplicados por programa + fecha
            using (var cmdDup = new SqlCommand(@"
                SELECT COUNT(1)
                FROM BloqueMusical
                WHERE ProgramaRadioId = @ProgramaId
                  AND Fecha = @Fecha
                  AND Id <> @Id", conn))
            {
                cmdDup.Parameters.AddWithValue("@ProgramaId", bloque.ProgramaRadioId);
                cmdDup.Parameters.AddWithValue("@Fecha", bloque.Fecha.Date);
                cmdDup.Parameters.AddWithValue("@Id", bloque.Id);

                var count = (int)cmdDup.ExecuteScalar();
                if (count > 0)
                    throw new Exception("Ya existe un bloque para este programa en esa fecha.");
            }
        }
    }
}
