using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;

namespace ProyectoFinalRadio.DataSql
{
    public class AdoNetReportesService
    {
        private readonly string _connString;

        public AdoNetReportesService()
        {
            _connString = ConfigurationManager
                .ConnectionStrings["Estacion_Radio"]!
                .ConnectionString;
        }

        
        public List<object> GetTop5CancionesUltimoMes()
        {
            var lista = new List<object>();

            using var conn = new SqlConnection(_connString);
            using var cmd = new SqlCommand(@"
                SELECT TOP 5
                    C.Id,
                    C.Titulo,
                    C.Artista,
                    C.Anio,
                    C.Genero,
                    C.Duracion,
                    C.NivelSufrimiento,
                    COUNT(*) AS VecesUsada
                FROM BloqueMusical B
                INNER JOIN BloqueCancion BC ON B.Id = BC.BloqueMusicalId
                INNER JOIN Cancion C ON C.Id = BC.CancionId
                WHERE B.Fecha >= DATEADD(MONTH, -1, CAST(GETDATE() AS date))
                GROUP BY
                    C.Id, C.Titulo, C.Artista, C.Anio,
                    C.Genero, C.Duracion, C.NivelSufrimiento
                ORDER BY VecesUsada DESC;", conn);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new
                {
                    Id = (int)reader["Id"],
                    Titulo = (string)reader["Titulo"],
                    Artista = (string)reader["Artista"],
                    Anio = (int)reader["Anio"],
                    Genero = (int)reader["Genero"],           // puedes mapear a enum si quieres
                    Duracion = (TimeSpan)reader["Duracion"],
                    NivelSufrimiento = (int)reader["NivelSufrimiento"],
                    VecesUsada = (int)reader["VecesUsada"]
                });
            }

            return lista;
        }

        // ----------------------------------------------------
        //  PROMEDIO RATING POR PROGRAMA
        // ----------------------------------------------------
        public List<object> GetPromedioRatingPorPrograma()
        {
            var lista = new List<object>();

            using var conn = new SqlConnection(_connString);
            using var cmd = new SqlCommand(@"
                SELECT
                    P.Id,
                    P.Nombre,
                    AVG(CAST(R.Rating AS float)) AS PromedioRating
                FROM ProgramaRadio P
                LEFT JOIN BloqueMusical B ON B.ProgramaRadioId = P.Id
                LEFT JOIN ReaccionAudiencia R ON R.BloqueMusicalId = B.Id
                GROUP BY P.Id, P.Nombre
                ORDER BY P.Nombre;", conn);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                double promedio = reader["PromedioRating"] == DBNull.Value
                    ? 0
                    : Convert.ToDouble(reader["PromedioRating"]);

                lista.Add(new
                {
                    ProgramaId = (int)reader["Id"],
                    Programa = (string)reader["Nombre"],
                    PromedioRating = Math.Round(promedio, 2)
                });
            }

            return lista;
        }

        public List<object> GetActividadPorDia()
        {
            var lista = new List<object>();

            using var conn = new SqlConnection(_connString);
            using var cmd = new SqlCommand(@"
        SELECT 
            CONVERT(date, FechaHora) AS Fecha,
            COUNT(*) AS Actividad
        FROM ReaccionAudiencia
        GROUP BY CONVERT(date, FechaHora)
        ORDER BY CONVERT(date, FechaHora);", conn);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var fecha = (DateTime)reader["Fecha"];
                int actividad = (int)reader["Actividad"];

                lista.Add(new
                {
                    Fecha = fecha.ToShortDateString(),
                    Actividad = actividad
                });
            }

            return lista;
        }
    }
}
