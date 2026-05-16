using Microsoft.Data.SqlClient;
using Mundial2026.Helpers;
using Mundial2026.Models;

namespace Mundial2026.DAL;

public class PartidoDAL
{
    public List<Partido> ListarTodos()
    {
        var lista = new List<Partido>();
        const string sql = "SELECT * FROM vw_partidos_completo ORDER BY fecha_hora";
        using var conn   = ConexionDB.ObtenerConexion();
        using var cmd    = new SqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            lista.Add(MapearPartido(reader));
        return lista;
    }

    public List<Partido> ObtenerPorEstadio(string nombreEstadio)
    {
        var lista = new List<Partido>();
        using var conn = ConexionDB.ObtenerConexion();
        using var cmd  = new SqlCommand("sp_partidos_por_estadio", conn)
        {
            CommandType = System.Data.CommandType.StoredProcedure
        };
        cmd.Parameters.AddWithValue("@estadio_nombre", nombreEstadio);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            lista.Add(new Partido
            {
                FechaHora             = reader.GetDateTime(reader.GetOrdinal("fecha_hora")),
                NombreEquipoLocal     = reader.GetString(reader.GetOrdinal("equipo_local")),
                NombreEquipoVisitante = reader.GetString(reader.GetOrdinal("equipo_visitante")),
                NombreGrupo           = reader.GetString(reader.GetOrdinal("grupo")),
                NombreEstadio         = reader.GetString(reader.GetOrdinal("estadio")),
                Ciudad                = reader.GetString(reader.GetOrdinal("ciudad")),
                PaisAnfitrion         = reader.GetString(reader.GetOrdinal("pais_anfitrion"))
            });
        }
        return lista;
    }

    public int Insertar(Partido p)
    {
        const string sql = @"
            INSERT INTO Partido (fecha_hora, id_estadio, id_grupo, id_equipo_local, id_equipo_visitante)
            VALUES (@fecha, @estadio, @grupo, @local, @visitante);
            SELECT SCOPE_IDENTITY();";

        using var conn = ConexionDB.ObtenerConexion();
        using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@fecha",    p.FechaHora);
        cmd.Parameters.AddWithValue("@estadio",  p.IdEstadio);
        cmd.Parameters.AddWithValue("@grupo",    p.IdGrupo);
        cmd.Parameters.AddWithValue("@local",    p.IdEquipoLocal);
        cmd.Parameters.AddWithValue("@visitante",p.IdEquipoVisitante);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void Actualizar(Partido p)
    {
        const string sql = @"
            UPDATE Partido
            SET fecha_hora = @fecha, id_estadio = @estadio, id_grupo = @grupo,
                id_equipo_local = @local, id_equipo_visitante = @visitante,
                goles_local = @glocal, goles_visitante = @gvisitante
            WHERE id_partido = @id";

        using var conn = ConexionDB.ObtenerConexion();
        using var cmd  = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@fecha",      p.FechaHora);
        cmd.Parameters.AddWithValue("@estadio",    p.IdEstadio);
        cmd.Parameters.AddWithValue("@grupo",      p.IdGrupo);
        cmd.Parameters.AddWithValue("@local",      p.IdEquipoLocal);
        cmd.Parameters.AddWithValue("@visitante",  p.IdEquipoVisitante);
        cmd.Parameters.AddWithValue("@glocal",     p.GolesLocal);
        cmd.Parameters.AddWithValue("@gvisitante", p.GolesVisitante);
        cmd.Parameters.AddWithValue("@id",         p.IdPartido);
        cmd.ExecuteNonQuery();
    }

    public void Eliminar(int id)
    {
        using var conn = ConexionDB.ObtenerConexion();
        using var cmd  = new SqlCommand("DELETE FROM Partido WHERE id_partido = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    // ── Consulta C3: equipo más costoso por país anfitrión ────────────────
    public List<(string Pais, string Equipo, decimal Valor)> EquipoMasCostosoPorPais()
    {
        var lista = new List<(string, string, decimal)>();
        using var conn = ConexionDB.ObtenerConexion();
        using var cmd  = new SqlCommand("sp_equipo_mas_costoso_por_pais", conn)
        {
            CommandType = System.Data.CommandType.StoredProcedure
        };
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            lista.Add((
                reader.GetString(reader.GetOrdinal("pais_anfitrion")),
                reader.GetString(reader.GetOrdinal("equipo")),
                reader.GetDecimal(reader.GetOrdinal("valor_total"))
            ));
        }
        return lista;
    }

    private static Partido MapearPartido(SqlDataReader r) => new()
    {
        IdPartido             = r.GetInt32(r.GetOrdinal("id_partido")),
        FechaHora             = r.GetDateTime(r.GetOrdinal("fecha_hora")),
        NombreEquipoLocal     = r.GetString(r.GetOrdinal("equipo_local")),
        NombreEquipoVisitante = r.GetString(r.GetOrdinal("equipo_visitante")),
        GolesLocal            = r.GetInt32(r.GetOrdinal("goles_local")),
        GolesVisitante        = r.GetInt32(r.GetOrdinal("goles_visitante")),
        NombreEstadio         = r.GetString(r.GetOrdinal("estadio")),
        Ciudad                = r.GetString(r.GetOrdinal("ciudad")),
        PaisAnfitrion         = r.GetString(r.GetOrdinal("pais_anfitrion")),
        NombreGrupo           = r.GetString(r.GetOrdinal("grupo"))
    };
}
