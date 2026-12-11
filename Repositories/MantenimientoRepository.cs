using CrudMantenimientos.Models;
using Microsoft.Data.SqlClient;

namespace CrudMantenimientos.Repositories
{
    public class MantenimientoRepository
    {
        private readonly string _connectionString;

        public MantenimientoRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Falta la cadena de conexión DefaultConnection.");
        }

        public List<Mantenimiento> ObtenerTodos()
        {
            var lista = new List<Mantenimiento>();
            const string sql = @"
                SELECT m.Id, m.IdVehiculo, m.IdTipoMantenimiento, m.Fecha, m.Hora,
                       m.Kilometraje, m.Estado, m.Observaciones,
                       v.Placa, t.Nombre
                FROM Mantenimientos m
                INNER JOIN Vehiculos v ON m.IdVehiculo = v.Id
                INNER JOIN TiposMantenimiento t ON m.IdTipoMantenimiento = t.Id
                ORDER BY m.Fecha DESC, m.Hora DESC, m.Id DESC;";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);
            conn.Open();

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Mantenimiento
                {
                    Id = reader.GetInt32(0),
                    IdVehiculo = reader.GetInt32(1),
                    IdTipoMantenimiento = reader.GetInt32(2),
                    Fecha = reader.GetDateTime(3),
                    Hora = reader.GetTimeSpan(4),
                    Kilometraje = reader.GetInt32(5),
                    Estado = reader.GetString(6),
                    Observaciones = reader.IsDBNull(7) ? null : reader.GetString(7),
                    PlacaVehiculo = reader.GetString(8),
                    NombreTipoMantenimiento = reader.GetString(9)
                });
            }

            return lista;
        }

        public Mantenimiento? ObtenerPorId(int id)
        {
            const string sql = @"
                SELECT m.Id, m.IdVehiculo, m.IdTipoMantenimiento, m.Fecha, m.Hora,
                       m.Kilometraje, m.Estado, m.Observaciones,
                       v.Placa, t.Nombre
                FROM Mantenimientos m
                INNER JOIN Vehiculos v ON m.IdVehiculo = v.Id
                INNER JOIN TiposMantenimiento t ON m.IdTipoMantenimiento = t.Id
                WHERE m.Id = @Id;";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();

            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;

            return new Mantenimiento
            {
                Id = reader.GetInt32(0),
                IdVehiculo = reader.GetInt32(1),
                IdTipoMantenimiento = reader.GetInt32(2),
                Fecha = reader.GetDateTime(3),
                Hora = reader.GetTimeSpan(4),
                Kilometraje = reader.GetInt32(5),
                Estado = reader.GetString(6),
                Observaciones = reader.IsDBNull(7) ? null : reader.GetString(7),
                PlacaVehiculo = reader.GetString(8),
                NombreTipoMantenimiento = reader.GetString(9)
            };
        }

        public int Crear(Mantenimiento m)
        {
            const string sql = @"
                INSERT INTO Mantenimientos
                    (IdVehiculo, IdTipoMantenimiento, Fecha, Hora, Kilometraje, Estado, Observaciones)
                VALUES
                    (@IdVehiculo, @IdTipoMantenimiento, @Fecha, @Hora, @Kilometraje, @Estado, @Observaciones);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@IdVehiculo", m.IdVehiculo);
            cmd.Parameters.AddWithValue("@IdTipoMantenimiento", m.IdTipoMantenimiento);
            cmd.Parameters.AddWithValue("@Fecha", m.Fecha.Date);
            cmd.Parameters.AddWithValue("@Hora", m.Hora);
            cmd.Parameters.AddWithValue("@Kilometraje", m.Kilometraje);
            cmd.Parameters.AddWithValue("@Estado", m.Estado);
            cmd.Parameters.AddWithValue("@Observaciones", (object?)m.Observaciones ?? DBNull.Value);

            conn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public bool Actualizar(Mantenimiento m)
        {
            const string sql = @"
                UPDATE Mantenimientos
                SET IdVehiculo = @IdVehiculo,
                    IdTipoMantenimiento = @IdTipoMantenimiento,
                    Fecha = @Fecha,
                    Hora = @Hora,
                    Kilometraje = @Kilometraje,
                    Estado = @Estado,
                    Observaciones = @Observaciones
                WHERE Id = @Id;";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", m.Id);
            cmd.Parameters.AddWithValue("@IdVehiculo", m.IdVehiculo);
            cmd.Parameters.AddWithValue("@IdTipoMantenimiento", m.IdTipoMantenimiento);
            cmd.Parameters.AddWithValue("@Fecha", m.Fecha.Date);
            cmd.Parameters.AddWithValue("@Hora", m.Hora);
            cmd.Parameters.AddWithValue("@Kilometraje", m.Kilometraje);
            cmd.Parameters.AddWithValue("@Estado", m.Estado);
            cmd.Parameters.AddWithValue("@Observaciones", (object?)m.Observaciones ?? DBNull.Value);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool CambiarEstado(int id, string estado)
        {
            const string sql = "UPDATE Mantenimientos SET Estado = @Estado WHERE Id = @Id;";
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@Estado", estado);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Eliminar(int id)
        {
            const string sql = "DELETE FROM Mantenimientos WHERE Id = @Id;";
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}