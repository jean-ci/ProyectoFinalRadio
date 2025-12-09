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
    public class AdoNetCancionService : ICancionService
    {
        private readonly string _connString;

        public AdoNetCancionService()
        {
            _connString = ConfigurationManager.ConnectionStrings["Estacion_Radio"]!.ConnectionString;
        }

        // ---------- Mapeo de DataRecord -> Cancion ----------
        private static Cancion MapCancion(IDataRecord r)
        {
            return new Cancion
            {
                Id = (int)r["Id"],
                Titulo = (string)r["Titulo"],
                Artista = (string)r["Artista"],
                Anio = (int)r["Anio"],
                Genero = (GeneroMusical)(int)r["Genero"],
                Duracion = (TimeSpan)r["Duracion"],
                NivelSufrimiento = (int)r["NivelSufrimiento"]
            };
        }

        // ---------- CRUD ----------

        public Cancion Crear(Cancion c)
        {
            Validar(c);

            using var conn = new SqlConnection(_connString);
            using var cmd = new SqlCommand(@"
                INSERT INTO Cancion (Titulo, Artista, Anio, Genero, Duracion, NivelSufrimiento)
                VALUES (@Titulo, @Artista, @Anio, @Genero, @Duracion, @NivelSufrimiento);
                SELECT SCOPE_IDENTITY();", conn);

            cmd.Parameters.AddWithValue("@Titulo", c.Titulo);
            cmd.Parameters.AddWithValue("@Artista", c.Artista);
            cmd.Parameters.AddWithValue("@Anio", c.Anio);
            cmd.Parameters.AddWithValue("@Genero", (int)c.Genero);
            cmd.Parameters.AddWithValue("@Duracion", c.Duracion);
            cmd.Parameters.AddWithValue("@NivelSufrimiento", c.NivelSufrimiento);

            conn.Open();
            var id = Convert.ToInt32(cmd.ExecuteScalar());
            c.Id = id;

            return c;
        }

        public Cancion ObtenerPorId(int id)
        {
            using var conn = new SqlConnection(_connString);
            using var cmd = new SqlCommand(@"
                SELECT Id, Titulo, Artista, Anio, Genero, Duracion, NivelSufrimiento
                FROM Cancion
                WHERE Id = @Id", conn);

            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            using var reader = cmd.ExecuteReader();

            if (!reader.Read())
                throw new Exception($"No existe una canción con Id {id}.");

            return MapCancion(reader);
        }

        public IEnumerable<Cancion> ObtenerTodas()
        {
            var lista = new List<Cancion>();

            using var conn = new SqlConnection(_connString);
            using var cmd = new SqlCommand(@"
                SELECT Id, Titulo, Artista, Anio, Genero, Duracion, NivelSufrimiento
                FROM Cancion", conn);

            conn.Open();
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(MapCancion(reader));
            }

            return lista;
        }

        public void Actualizar(Cancion c)
        {
            Validar(c);

            using var conn = new SqlConnection(_connString);
            using var cmd = new SqlCommand(@"
                UPDATE Cancion
                SET Titulo = @Titulo,
                    Artista = @Artista,
                    Anio = @Anio,
                    Genero = @Genero,
                    Duracion = @Duracion,
                    NivelSufrimiento = @NivelSufrimiento
                WHERE Id = @Id", conn);

            cmd.Parameters.AddWithValue("@Id", c.Id);
            cmd.Parameters.AddWithValue("@Titulo", c.Titulo);
            cmd.Parameters.AddWithValue("@Artista", c.Artista);
            cmd.Parameters.AddWithValue("@Anio", c.Anio);
            cmd.Parameters.AddWithValue("@Genero", (int)c.Genero);
            cmd.Parameters.AddWithValue("@Duracion", c.Duracion);
            cmd.Parameters.AddWithValue("@NivelSufrimiento", c.NivelSufrimiento);

            conn.Open();
            int filas = cmd.ExecuteNonQuery();

            if (filas == 0)
                throw new Exception("No se actualizó ninguna fila. ¿La canción aún existe?");
        }

        public void Eliminar(int id)
        {
            using var conn = new SqlConnection(_connString);
            using var cmd = new SqlCommand("DELETE FROM Cancion WHERE Id = @Id", conn);

            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            int filas = cmd.ExecuteNonQuery();

            if (filas == 0)
                throw new Exception("No se eliminó ninguna canción. ¿El Id es correcto?");
        }

        // ---------- Búsquedas adicionales ----------

        public IEnumerable<Cancion> BuscarPorArtista(string artista)
        {
            artista = artista.Trim();

            var lista = new List<Cancion>();

            using var conn = new SqlConnection(_connString);
            using var cmd = new SqlCommand(@"
                SELECT Id, Titulo, Artista, Anio, Genero, Duracion, NivelSufrimiento
                FROM Cancion
                WHERE Artista LIKE @Artista", conn);

            cmd.Parameters.AddWithValue("@Artista", "%" + artista + "%");

            conn.Open();
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(MapCancion(reader));
            }

            return lista;
        }

        public IEnumerable<Cancion> BuscarPorGenero(GeneroMusical genero)
        {
            var lista = new List<Cancion>();

            using var conn = new SqlConnection(_connString);
            using var cmd = new SqlCommand(@"
                SELECT Id, Titulo, Artista, Anio, Genero, Duracion, NivelSufrimiento
                FROM Cancion
                WHERE Genero = @Genero", conn);

            cmd.Parameters.AddWithValue("@Genero", (int)genero);

            conn.Open();
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(MapCancion(reader));
            }

            return lista;
        }

        // ---------- MISMAS VALIDACIONES QUE TU `CancionService` ----------
        private void Validar(Cancion c)
        {
            if (string.IsNullOrWhiteSpace(c.Titulo))
                throw new Exception("El título no puede estar vacío.");

            if (string.IsNullOrWhiteSpace(c.Artista))
                throw new Exception("El artista no puede estar vacío.");

            if (c.Anio < 1900 || c.Anio > DateTime.Now.Year)
                throw new Exception("El año de la canción no es válido.");

            if (c.NivelSufrimiento < 1 || c.NivelSufrimiento > 5)
                throw new Exception("El nivel de sufrimiento debe estar entre 1 y 5.");

            if (c.Duracion.TotalSeconds <= 0)
                throw new Exception("La duración debe ser mayor a cero.");
        }
    }
}

