using CrudMantenimientos.Models;
using Microsoft.Data.SqlClient;

namespace CrudMantenimientos.Repositories
{
    public class CatalogoRepository
    {
        private readonly string _connectionString;

        public CatalogoRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Falta la cadena de conexión DefaultConnection.");
        }

        public List<Vehiculo> ObtenerVehiculos()
        {
            var lista = new List<Vehiculo>();
            const string sql = @"
                SELECT Id, Placa, Marca, Modelo, Anio, Kilometraje
                FROM Vehiculos
                ORDER BY Placa ASC;";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);
            conn.Open();

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Vehiculo
                {
                    Id = reader.GetInt32(0),
                    Placa = reader.GetString(1),
                    Marca = reader.GetString(2),
                    Modelo = reader.GetString(3),
                    Anio = reader.GetInt32(4),
                    Kilometraje = reader.GetInt32(5)
                });
            }

            return lista;
        }

        public List<TipoMantenimiento> ObtenerTiposMantenimiento()
        {
            var lista = new List<TipoMantenimiento>();
            const string sql = @"
                SELECT Id, Nombre, Descripcion
                FROM TiposMantenimiento
                ORDER BY Nombre ASC;";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);
            conn.Open();

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new TipoMantenimiento
                {
                    Id = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    Descripcion = reader.IsDBNull(2) ? null : reader.GetString(2)
                });
            }

            return lista;
        }

        public bool ExisteVehiculo(int idVehiculo)
        {
            const string sql = "SELECT COUNT(1) FROM Vehiculos WHERE Id = @Id;";
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", idVehiculo);
            conn.Open();

            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public bool ExisteTipoMantenimiento(int idTipo)
        {
            const string sql = "SELECT COUNT(1) FROM TiposMantenimiento WHERE Id = @Id;";
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", idTipo);
            conn.Open();

            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }
    }
}