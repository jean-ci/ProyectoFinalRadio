using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;
using ProyectoFinalRadio.Domain;
using ProyectoFinalRadio.Domain.Enums;
using ProyectoFinalRadio.Services.Interfaces;

namespace ProyectoFinalRadio.DataSql
{
    public class AdoNetReaccionAudienciaService : IReaccionAudienciaService
    {
        private readonly string _connString;

        public AdoNetReaccionAudienciaService()
        {
            _connString = ConfigurationManager.ConnectionStrings["Estacion_Radio"]!.ConnectionString;
        }

        // ----------------------------------------------------
        //  MAPEO
        // ----------------------------------------------------
        private static ReaccionAudiencia MapReaccion(IDataRecord r)
        {
            return new ReaccionAudiencia
            {
                Id = (int)r["Id"],
                BloqueMusicalId = (int)r["BloqueMusicalId"],
                CancionId = r["CancionId"] == DBNull.Value
                    ? (int?)null
                    : (int)r["CancionId"],
                NumeroMensajes = (int)r["NumeroMensajes"],
                TipoReaccion = (TipoReaccion)(int)r["TipoReaccion"],
                Rating = (int)r["Rating"],
                FechaHora = (DateTime)r["FechaHora"],
                // Navegaciones BloqueMusical / Cancion quedan null
            };
        }

        // ----------------------------------------------------
        //  C R E A R
        // ----------------------------------------------------
        public ReaccionAudiencia Crear(ReaccionAudiencia r)
        {
            Validar(r);

            if (r.FechaHora == default)
                r.FechaHora = DateTime.Now;

            using var conn = new SqlConnection(_connString);
            using var cmd = new SqlCommand(@"
                INSERT INTO ReaccionAudiencia
                    (BloqueMusicalId, CancionId, NumeroMensajes, TipoReaccion, Rating, FechaHora)
                VALUES
                    (@BloqueMusicalId, @CancionId, @NumeroMensajes, @TipoReaccion, @Rating, @FechaHora);
                SELECT SCOPE_IDENTITY();", conn);

            cmd.Parameters.AddWithValue("@BloqueMusicalId", r.BloqueMusicalId);
            if (r.CancionId == null)
                cmd.Parameters.AddWithValue("@CancionId", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@CancionId", r.CancionId.Value);

            cmd.Parameters.AddWithValue("@NumeroMensajes", r.NumeroMensajes);
            cmd.Parameters.AddWithValue("@TipoReaccion", (int)r.TipoReaccion);
            cmd.Parameters.AddWithValue("@Rating", r.Rating);
            cmd.Parameters.AddWithValue("@FechaHora", r.FechaHora);

            conn.Open();
            r.Id = Convert.ToInt32(cmd.ExecuteScalar());

            return r;
        }

        // ----------------------------------------------------
        //  O B T E N E R   P O R   I D
        // ----------------------------------------------------
        public ReaccionAudiencia? ObtenerPorId(int id)
        {
            using var conn = new SqlConnection(_connString);
            using var cmd = new SqlCommand(@"
                SELECT Id, BloqueMusicalId, CancionId, NumeroMensajes, TipoReaccion, Rating, FechaHora
                FROM ReaccionAudiencia
                WHERE Id = @Id", conn);

            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            using var reader = cmd.ExecuteReader();

            if (!reader.Read())
                return null;

            return MapReaccion(reader);
        }

        // ----------------------------------------------------
        //  O B T E N E R   T O D A S
        // ----------------------------------------------------
        public List<ReaccionAudiencia> ObtenerTodas()
        {
            var lista = new List<ReaccionAudiencia>();

            using var conn = new SqlConnection(_connString);
            using var cmd = new SqlCommand(@"
                SELECT Id, BloqueMusicalId, CancionId, NumeroMensajes, TipoReaccion, Rating, FechaHora
                FROM ReaccionAudiencia", conn);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(MapReaccion(reader));
            }

            return lista;
        }

        // ----------------------------------------------------
        //  O B T E N E R   P O R   B L O Q U E
        // ----------------------------------------------------
        public IEnumerable<ReaccionAudiencia> ObtenerPorBloque(int bloqueId)
        {
            var lista = new List<ReaccionAudiencia>();

            using var conn = new SqlConnection(_connString);
            using var cmd = new SqlCommand(@"
                SELECT Id, BloqueMusicalId, CancionId, NumeroMensajes, TipoReaccion, Rating, FechaHora
                FROM ReaccionAudiencia
                WHERE BloqueMusicalId = @BloqueId", conn);

            cmd.Parameters.AddWithValue("@BloqueId", bloqueId);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(MapReaccion(reader));
            }

            return lista;
        }

        // ----------------------------------------------------
        //  O B T E N E R   P O R   C A N C I O N
        // ----------------------------------------------------
        public IEnumerable<ReaccionAudiencia> ObtenerPorCancion(int cancionId)
        {
            var lista = new List<ReaccionAudiencia>();

            using var conn = new SqlConnection(_connString);
            using var cmd = new SqlCommand(@"
                SELECT Id, BloqueMusicalId, CancionId, NumeroMensajes, TipoReaccion, Rating, FechaHora
                FROM ReaccionAudiencia
                WHERE CancionId = @CancionId", conn);

            cmd.Parameters.AddWithValue("@CancionId", cancionId);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(MapReaccion(reader));
            }

            return lista;
        }

        // ----------------------------------------------------
        //  A C T U A L I Z A R
        // ----------------------------------------------------
        public void Actualizar(ReaccionAudiencia r)
        {
            Validar(r);

            using var conn = new SqlConnection(_connString);
            using var cmd = new SqlCommand(@"
                UPDATE ReaccionAudiencia
                SET BloqueMusicalId = @BloqueMusicalId,
                    CancionId       = @CancionId,
                    NumeroMensajes  = @NumeroMensajes,
                    TipoReaccion    = @TipoReaccion,
                    Rating          = @Rating
                WHERE Id = @Id", conn);

            cmd.Parameters.AddWithValue("@Id", r.Id);
            cmd.Parameters.AddWithValue("@BloqueMusicalId", r.BloqueMusicalId);

            if (r.CancionId == null)
                cmd.Parameters.AddWithValue("@CancionId", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@CancionId", r.CancionId.Value);

            cmd.Parameters.AddWithValue("@NumeroMensajes", r.NumeroMensajes);
            cmd.Parameters.AddWithValue("@TipoReaccion", (int)r.TipoReaccion);
            cmd.Parameters.AddWithValue("@Rating", r.Rating);

            conn.Open();
            int filas = cmd.ExecuteNonQuery();
            if (filas == 0)
                throw new Exception("La reacción no existe o no se pudo actualizar.");
        }

        // ----------------------------------------------------
        //  E L I M I N A R
        // ----------------------------------------------------
        public void Eliminar(int id)
        {
            using var conn = new SqlConnection(_connString);
            using var cmd = new SqlCommand(
                "DELETE FROM ReaccionAudiencia WHERE Id = @Id", conn);

            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        // ----------------------------------------------------
        //  V A L I D A R
        // ----------------------------------------------------
        private void Validar(ReaccionAudiencia r)
        {
            if (r.Rating < 1 || r.Rating > 5)
                throw new Exception("El rating debe estar entre 1 y 5.");

            if (r.NumeroMensajes < 0)
                throw new Exception("El número de mensajes no puede ser negativo.");

            using var conn = new SqlConnection(_connString);
            conn.Open();

            // Bloque existe
            using (var cmd = new SqlCommand(
                "SELECT COUNT(1) FROM BloqueMusical WHERE Id = @Id", conn))
            {
                cmd.Parameters.AddWithValue("@Id", r.BloqueMusicalId);
                int count = (int)cmd.ExecuteScalar()!;
                if (count == 0)
                    throw new Exception("El bloque asociado no existe.");
            }

            // Canción existe (si se indicó)
            if (r.CancionId != null)
            {
                using var cmd = new SqlCommand(
                    "SELECT COUNT(1) FROM Cancion WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", r.CancionId.Value);
                int count = (int)cmd.ExecuteScalar()!;
                if (count == 0)
                    throw new Exception("La canción seleccionada no existe.");
            }
        }
    }
}
