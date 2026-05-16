using Microsoft.Data.SqlClient;
using Mundial2026.Helpers;
using Mundial2026.Models;

namespace Mundial2026.DAL;

public class EquipoDAL
{
    public List<Equipo> ListarTodos()
    {
        var lista = new List<Equipo>();
        const string sql = @"
            SELECT e.id_equipo, e.nombre, e.pais, e.valor_total_equipo,
                   e.id_confederacion, c.nombre AS conf_nombre, c.siglas
            FROM Equipo e
            INNER JOIN Confederacion c ON e.id_confederacion = c.id_confederacion
            ORDER BY e.nombre";

        using var conn   = ConexionDB.ObtenerConexion();
        using var cmd    = new SqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            lista.Add(MapearEquipo(reader));
        return lista;
    }

    public Equipo? ObtenerPorId(int id)
    {
        const string sql = @"
            SELECT e.id_equipo, e.nombre, e.pais, e.valor_total_equipo,
                   e.id_confederacion, c.nombre AS conf_nombre, c.siglas
            FROM Equipo e
            INNER JOIN Confederacion c ON e.id_confederacion = c.id_confederacion
            WHERE e.id_equipo = @id";

        using var conn   = ConexionDB.ObtenerConexion();
        using var cmd    = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapearEquipo(reader) : null;
    }

    public int Insertar(Equipo e)
    {
        const string sql = @"
            INSERT INTO Equipo (nombre, pais, id_confederacion)
            VALUES (@nombre, @pais, @id_conf);
            SELECT SCOPE_IDENTITY();";

        using var conn = ConexionDB.ObtenerConexion();
        using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@nombre",  e.Nombre);
        cmd.Parameters.AddWithValue("@pais",    e.Pais);
        cmd.Parameters.AddWithValue("@id_conf", e.IdConfederacion);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void Actualizar(Equipo e)
    {
        const string sql = @"
            UPDATE Equipo
            SET nombre = @nombre, pais = @pais, id_confederacion = @id_conf
            WHERE id_equipo = @id";

        using var conn = ConexionDB.ObtenerConexion();
        using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@nombre",  e.Nombre);
        cmd.Parameters.AddWithValue("@pais",    e.Pais);
        cmd.Parameters.AddWithValue("@id_conf", e.IdConfederacion);
        cmd.Parameters.AddWithValue("@id",      e.IdEquipo);
        cmd.ExecuteNonQuery();
    }

    public void Eliminar(int id)
    {
        using var conn = ConexionDB.ObtenerConexion();
        using var cmd  = new SqlCommand("DELETE FROM Equipo WHERE id_equipo = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    private static Equipo MapearEquipo(SqlDataReader r) => new()
    {
        IdEquipo           = r.GetInt32(r.GetOrdinal("id_equipo")),
        Nombre             = r.GetString(r.GetOrdinal("nombre")),
        Pais               = r.GetString(r.GetOrdinal("pais")),
        ValorTotalEquipo   = r.GetDecimal(r.GetOrdinal("valor_total_equipo")),
        IdConfederacion    = r.GetInt32(r.GetOrdinal("id_confederacion")),
        NombreConfederacion = r.GetString(r.GetOrdinal("conf_nombre")),
        SiglasConfederacion = r.GetString(r.GetOrdinal("siglas"))
    };
}
