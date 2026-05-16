using Microsoft.Data.SqlClient;
using Mundial2026.Helpers;
using Mundial2026.Models;

namespace Mundial2026.DAL;

/// <summary>
/// Acceso a datos para DirectorTecnico.
/// Relación 1:1 con Equipo (un equipo tiene exactamente un DT).
/// </summary>
public class DirectorTecnicoDAL
{
    public List<DirectorTecnico> ListarTodos()
    {
        var lista = new List<DirectorTecnico>();
        const string sql = @"
            SELECT dt.id_dt, dt.nombre, dt.nacionalidad, dt.fecha_nacimiento,
                   dt.id_equipo, e.nombre AS equipo_nombre
            FROM   DirectorTecnico dt
            INNER JOIN Equipo e ON dt.id_equipo = e.id_equipo
            ORDER BY e.nombre";

        using var conn   = ConexionDB.ObtenerConexion();
        using var cmd    = new SqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            lista.Add(MapearDT(reader));
        return lista;
    }

    public DirectorTecnico? ObtenerPorEquipo(int idEquipo)
    {
        const string sql = @"
            SELECT dt.id_dt, dt.nombre, dt.nacionalidad, dt.fecha_nacimiento,
                   dt.id_equipo, e.nombre AS equipo_nombre
            FROM   DirectorTecnico dt
            INNER JOIN Equipo e ON dt.id_equipo = e.id_equipo
            WHERE  dt.id_equipo = @id";

        using var conn   = ConexionDB.ObtenerConexion();
        using var cmd    = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", idEquipo);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapearDT(reader) : null;
    }

    public int Insertar(DirectorTecnico dt)
    {
        const string sql = @"
            INSERT INTO DirectorTecnico (nombre, nacionalidad, fecha_nacimiento, id_equipo)
            VALUES (@nombre, @nac, @fnac, @id_equipo);
            SELECT SCOPE_IDENTITY();";

        using var conn = ConexionDB.ObtenerConexion();
        using var cmd  = new SqlCommand(sql, conn);
        AgregarParametros(cmd, dt);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void Actualizar(DirectorTecnico dt)
    {
        const string sql = @"
            UPDATE DirectorTecnico
            SET nombre = @nombre, nacionalidad = @nac,
                fecha_nacimiento = @fnac, id_equipo = @id_equipo
            WHERE id_dt = @id";

        using var conn = ConexionDB.ObtenerConexion();
        using var cmd  = new SqlCommand(sql, conn);
        AgregarParametros(cmd, dt);
        cmd.Parameters.AddWithValue("@id", dt.IdDt);
        cmd.ExecuteNonQuery();
    }

    public void Eliminar(int id)
    {
        using var conn = ConexionDB.ObtenerConexion();
        using var cmd  = new SqlCommand("DELETE FROM DirectorTecnico WHERE id_dt = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    /// <summary>
    /// Devuelve los equipos que aún NO tienen DT asignado.
    /// Útil para el ComboBox al crear un nuevo DT.
    /// </summary>
    public List<Equipo> EquiposSinDT()
    {
        var lista = new List<Equipo>();
        const string sql = @"
            SELECT e.id_equipo, e.nombre, e.pais
            FROM   Equipo e
            WHERE  e.id_equipo NOT IN (SELECT id_equipo FROM DirectorTecnico)
            ORDER BY e.nombre";

        using var conn   = ConexionDB.ObtenerConexion();
        using var cmd    = new SqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            lista.Add(new Equipo
            {
                IdEquipo = reader.GetInt32(0),
                Nombre   = reader.GetString(1),
                Pais     = reader.GetString(2)
            });
        return lista;
    }

    // ── Helpers ───────────────────────────────────────────────────────────

    private static void AgregarParametros(SqlCommand cmd, DirectorTecnico dt)
    {
        cmd.Parameters.AddWithValue("@nombre",    dt.Nombre);
        cmd.Parameters.AddWithValue("@nac",       dt.Nacionalidad);
        cmd.Parameters.AddWithValue("@fnac",      dt.FechaNacimiento);
        cmd.Parameters.AddWithValue("@id_equipo", dt.IdEquipo);
    }

    private static DirectorTecnico MapearDT(SqlDataReader r) => new()
    {
        IdDt            = r.GetInt32(r.GetOrdinal("id_dt")),
        Nombre          = r.GetString(r.GetOrdinal("nombre")),
        Nacionalidad    = r.GetString(r.GetOrdinal("nacionalidad")),
        FechaNacimiento = r.GetDateTime(r.GetOrdinal("fecha_nacimiento")),
        IdEquipo        = r.GetInt32(r.GetOrdinal("id_equipo")),
        NombreEquipo    = r.GetString(r.GetOrdinal("equipo_nombre"))
    };
}
