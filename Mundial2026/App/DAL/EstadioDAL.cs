using Microsoft.Data.SqlClient;
using Mundial2026.Helpers;
using Mundial2026.Models;

namespace Mundial2026.DAL;

/// <summary>
/// Acceso a datos para Estadio, Ciudad y PaisAnfitrion.
/// </summary>
public class EstadioDAL
{
    // ── Estadios ──────────────────────────────────────────────────────────

    public List<Estadio> ListarTodos()
    {
        var lista = new List<Estadio>();
        const string sql = @"
            SELECT e.id_estadio, e.nombre, e.capacidad,
                   e.id_ciudad, ci.nombre AS ciudad_nombre,
                   pa.nombre AS pais_anfitrion
            FROM   Estadio e
            INNER JOIN Ciudad        ci ON e.id_ciudad          = ci.id_ciudad
            INNER JOIN PaisAnfitrion pa ON ci.id_pais_anfitrion = pa.id_pais_anfitrion
            ORDER BY pa.nombre, ci.nombre, e.nombre";

        using var conn   = ConexionDB.ObtenerConexion();
        using var cmd    = new SqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            lista.Add(MapearEstadio(reader));
        return lista;
    }

    public int Insertar(Estadio e)
    {
        const string sql = @"
            INSERT INTO Estadio (nombre, capacidad, id_ciudad)
            VALUES (@nombre, @capacidad, @id_ciudad);
            SELECT SCOPE_IDENTITY();";

        using var conn = ConexionDB.ObtenerConexion();
        using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@nombre",    e.Nombre);
        cmd.Parameters.AddWithValue("@capacidad", e.Capacidad);
        cmd.Parameters.AddWithValue("@id_ciudad", e.IdCiudad);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void Actualizar(Estadio e)
    {
        const string sql = @"
            UPDATE Estadio
            SET nombre = @nombre, capacidad = @capacidad, id_ciudad = @id_ciudad
            WHERE id_estadio = @id";

        using var conn = ConexionDB.ObtenerConexion();
        using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@nombre",    e.Nombre);
        cmd.Parameters.AddWithValue("@capacidad", e.Capacidad);
        cmd.Parameters.AddWithValue("@id_ciudad", e.IdCiudad);
        cmd.Parameters.AddWithValue("@id",        e.IdEstadio);
        cmd.ExecuteNonQuery();
    }

    public void Eliminar(int id)
    {
        using var conn = ConexionDB.ObtenerConexion();
        using var cmd  = new SqlCommand("DELETE FROM Estadio WHERE id_estadio = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    // ── Ciudades (para el ComboBox del formulario) ────────────────────────

    public List<(int Id, string Nombre, string Pais)> ListarCiudades()
    {
        var lista = new List<(int, string, string)>();
        const string sql = @"
            SELECT ci.id_ciudad, ci.nombre, pa.nombre AS pais
            FROM   Ciudad ci
            INNER JOIN PaisAnfitrion pa ON ci.id_pais_anfitrion = pa.id_pais_anfitrion
            ORDER BY pa.nombre, ci.nombre";

        using var conn   = ConexionDB.ObtenerConexion();
        using var cmd    = new SqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            lista.Add((reader.GetInt32(0), reader.GetString(1), reader.GetString(2)));
        return lista;
    }

    // ── Mapper ────────────────────────────────────────────────────────────

    private static Estadio MapearEstadio(SqlDataReader r) => new()
    {
        IdEstadio     = r.GetInt32(r.GetOrdinal("id_estadio")),
        Nombre        = r.GetString(r.GetOrdinal("nombre")),
        Capacidad     = r.GetInt32(r.GetOrdinal("capacidad")),
        IdCiudad      = r.GetInt32(r.GetOrdinal("id_ciudad")),
        NombreCiudad  = r.GetString(r.GetOrdinal("ciudad_nombre")),
        PaisAnfitrion = r.GetString(r.GetOrdinal("pais_anfitrion"))
    };
}
