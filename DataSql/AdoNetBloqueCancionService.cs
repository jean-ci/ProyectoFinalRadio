using Microsoft.Data.SqlClient;
using ProyectoFinalRadio.Domain;
using ProyectoFinalRadio.Services.Interfaces;
using System.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinalRadio.DataSql
{
    public class AdoNetBloqueCancionService : IBloqueCancionService
    {
        private readonly string _connString;
        public AdoNetBloqueCancionService()
        {
            _connString = ConfigurationManager.ConnectionStrings["Estacion_Radio"]!.ConnectionString;
        }

        public void AgregarCancion(int bloqueId, int cancionId)
        {
            using var conn = new SqlConnection(_connString);
            conn.Open();

            // 1) Verificar que el bloque exista
            using (var cmd = new SqlCommand(
                "SELECT COUNT(1) FROM BloqueMusical WHERE Id = @Id", conn))
            {
                cmd.Parameters.AddWithValue("@Id", bloqueId);
                int count = (int)cmd.ExecuteScalar()!;
                if (count == 0)
                    throw new Exception("El bloque no existe.");
            }

            // 2) Verificar que la canción exista
            using (var cmd = new SqlCommand(
                "SELECT COUNT(1) FROM Cancion WHERE Id = @Id", conn))
            {
                cmd.Parameters.AddWithValue("@Id", cancionId);
                int count = (int)cmd.ExecuteScalar()!;
                if (count == 0)
                    throw new Exception("La canción no existe.");
            }

            // 3) Verificar que no esté repetida en el mismo bloque
            using (var cmd = new SqlCommand(@"
                SELECT COUNT(1)
                FROM BloqueCancion
                WHERE BloqueMusicalId = @BloqueId
                  AND CancionId = @CancionId", conn))
            {
                cmd.Parameters.AddWithValue("@BloqueId", bloqueId);
                cmd.Parameters.AddWithValue("@CancionId", cancionId);

                int count = (int)cmd.ExecuteScalar()!;
                if (count > 0)
                    throw new Exception("La canción ya está en el bloque.");
            }

            // 4) Insertar con Orden (último + 1)
            using (var cmd = new SqlCommand(@"
                INSERT INTO BloqueCancion (BloqueMusicalId, CancionId, Orden)
                VALUES (
                    @BloqueId,
                    @CancionId,
                    ISNULL(
                        (SELECT MAX(Orden) + 1
                         FROM BloqueCancion
                         WHERE BloqueMusicalId = @BloqueId),
                        1)
                );", conn))
            {
                cmd.Parameters.AddWithValue("@BloqueId", bloqueId);
                cmd.Parameters.AddWithValue("@CancionId", cancionId);

                cmd.ExecuteNonQuery();
            }
        }

        // ----------------------------------------------------
        //  Q U I T A R   C A N C I O N
        // ----------------------------------------------------
        public void QuitarCancion(int bloqueId, int cancionId)
        {
            using var conn = new SqlConnection(_connString);
            using var cmd = new SqlCommand(@"
                DELETE FROM BloqueCancion
                WHERE BloqueMusicalId = @BloqueId
                  AND CancionId = @CancionId", conn);

            cmd.Parameters.AddWithValue("@BloqueId", bloqueId);
            cmd.Parameters.AddWithValue("@CancionId", cancionId);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        // ----------------------------------------------------
        //  O B T E N E R   P O R   B L O Q U E
        // ----------------------------------------------------
        public IEnumerable<BloqueCancion> ObtenerPorBloque(int bloqueId)
        {
            var lista = new List<BloqueCancion>();

            using var conn = new SqlConnection(_connString);
            using var cmd = new SqlCommand(@"
                SELECT Id, BloqueMusicalId, CancionId, Orden
                FROM BloqueCancion
                WHERE BloqueMusicalId = @BloqueId
                ORDER BY Orden", conn);

            cmd.Parameters.AddWithValue("@BloqueId", bloqueId);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new BloqueCancion
                {
                    Id = (int)reader["Id"],
                    BloqueMusicalId = (int)reader["BloqueMusicalId"],
                    CancionId = (int)reader["CancionId"],
                    Orden = (int)reader["Orden"],
                    // Navegaciones quedan en null, las resuelves con otros servicios
                });
            }

            return lista;
        }

        // ----------------------------------------------------
        //  D U R A C I Ó N   T O T A L
        // ----------------------------------------------------
        public TimeSpan ObtenerDuracionTotal(int bloqueId)
        {
            using var conn = new SqlConnection(_connString);
            using var cmd = new SqlCommand(@"
        SELECT SUM(DATEDIFF(SECOND, '00:00:00', C.Duracion)) AS TotalSegundos
        FROM BloqueCancion BC
        INNER JOIN Cancion C ON C.Id = BC.CancionId
        WHERE BC.BloqueMusicalId = @BloqueId", conn);

            cmd.Parameters.AddWithValue("@BloqueId", bloqueId);

            conn.Open();
            var result = cmd.ExecuteScalar();

            if (result == null || result == DBNull.Value)
                return TimeSpan.Zero;

            int totalSegundos = (int)result;
            return TimeSpan.FromSeconds(totalSegundos);
        }


        // ----------------------------------------------------
        //  V A L I D A C I Ó N   D E   D U R A C I Ó N
        // ----------------------------------------------------
        public bool BloqueNoExcedeDuracion(int bloqueId, TimeSpan duracionMaxima)
        {
            return ObtenerDuracionTotal(bloqueId) <= duracionMaxima;
        }
    }
}