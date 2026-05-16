using Microsoft.Data.SqlClient;
using Mundial2026.Helpers;
using Mundial2026.Models;

namespace Mundial2026.DAL;

public class JugadorDAL
{
    public List<Jugador> ListarTodos()
    {
        var lista = new List<Jugador>();
        const string sql = "SELECT * FROM vw_jugadores_completo ORDER BY equipo_nombre, nombre";
        using var conn = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            lista.Add(MapearJugador(reader));
        return lista;
    }

    public List<Jugador> ListarPorEquipo(int idEquipo)
    {
        var lista = new List<Jugador>();
        const string sql = "SELECT * FROM vw_jugadores_completo WHERE id_equipo = @id ORDER BY nombre";
        using var conn = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", idEquipo);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            lista.Add(MapearJugador(reader));
        return lista;
    }

    public int Insertar(Jugador j)
    {
        const string sql = @"
            INSERT INTO Jugador (nombre, fecha_nacimiento, posicion, peso, estatura, valor_mercado, id_equipo)
            VALUES (@nombre, @fnac, @posicion, @peso, @estatura, @valor, @id_equipo);
            SELECT SCOPE_IDENTITY();";

        using var conn = ConexionDB.ObtenerConexion();
        if (ExisteJugadorEnEquipo(conn, j.Nombre, j.IdEquipo))
            throw new InvalidOperationException($"Ya existe el jugador '{j.Nombre}' en el equipo seleccionado.");

        using var cmd = new SqlCommand(sql, conn);
        AgregarParametros(cmd, j);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void Actualizar(Jugador j)
    {
        const string sql = @"
            UPDATE Jugador
            SET nombre = @nombre, fecha_nacimiento = @fnac, posicion = @posicion,
                peso = @peso, estatura = @estatura, valor_mercado = @valor, id_equipo = @id_equipo
            WHERE id_jugador = @id";

        using var conn = ConexionDB.ObtenerConexion();
        if (ExisteJugadorEnEquipo(conn, j.Nombre, j.IdEquipo, j.IdJugador))
            throw new InvalidOperationException($"Ya existe otro jugador con ese nombre en el mismo equipo.");

        using var cmd = new SqlCommand(sql, conn);
        AgregarParametros(cmd, j);
        cmd.Parameters.AddWithValue("@id", j.IdJugador);
        cmd.ExecuteNonQuery();
    }

    public void Eliminar(int id)
    {
        using var conn = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand("DELETE FROM Jugador WHERE id_jugador = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    // ── Consultas requeridas ───────────────────────────────────────────────

    public List<Jugador> JugadorMasCostosoPorConfederacion()
    {
        var lista = new List<Jugador>();
        using var conn = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand("sp_jugador_mas_costoso_por_confederacion", conn)
        {
            CommandType = System.Data.CommandType.StoredProcedure
        };
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            lista.Add(new Jugador
            {
                Nombre = reader.GetString(reader.GetOrdinal("jugador")),
                NombreEquipo = reader.GetString(reader.GetOrdinal("equipo")),
                Confederacion = reader.GetString(reader.GetOrdinal("confederacion")),
                ValorMercado = reader.GetDecimal(reader.GetOrdinal("valor_mercado")),
                Posicion = reader.GetString(reader.GetOrdinal("posicion"))
            });
        }
        return lista;
    }

    public List<Jugador> JugadoresMenores21()
    {
        var lista = new List<Jugador>();
        using var conn = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand("sp_jugadores_menores_21", conn)
        {
            CommandType = System.Data.CommandType.StoredProcedure
        };
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            lista.Add(new Jugador
            {
                NombreEquipo = reader.GetString(reader.GetOrdinal("equipo")),
                // Reutilizamos ValorMercado para transportar el conteo
                ValorMercado = reader.GetInt32(reader.GetOrdinal("jugadores_menores_21"))
            });
        }
        return lista;
    }

    /// <summary>Reporte R2: jugadores filtrados por peso, estatura y equipo.</summary>
    public List<Jugador> FiltrarJugadores(
        decimal? pesoMin, decimal? pesoMax,
        decimal? estaturaMin, decimal? estaturaMax,
        int? idEquipo)
    {
        var lista = new List<Jugador>();
        using var conn = ConexionDB.ObtenerConexion();
        using var cmd = new SqlCommand("sp_reporte_jugadores_filtro", conn)
        {
            CommandType = System.Data.CommandType.StoredProcedure
        };
        cmd.Parameters.AddWithValue("@peso_min", (object?)pesoMin ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@peso_max", (object?)pesoMax ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@estatura_min", (object?)estaturaMin ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@estatura_max", (object?)estaturaMax ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@id_equipo", (object?)idEquipo ?? DBNull.Value);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            lista.Add(new Jugador
            {
                Nombre = reader.GetString(reader.GetOrdinal("nombre")),
                NombreEquipo = reader.GetString(reader.GetOrdinal("equipo")),
                Posicion = reader.GetString(reader.GetOrdinal("posicion")),
                Peso = reader.GetDecimal(reader.GetOrdinal("peso")),
                Estatura = reader.GetDecimal(reader.GetOrdinal("estatura")),
                ValorMercado = reader.GetDecimal(reader.GetOrdinal("valor_mercado"))
            });
        }
        return lista;
    }

    // ── Helpers privados ──────────────────────────────────────────────────

    private static void AgregarParametros(SqlCommand cmd, Jugador j)
    {
        cmd.Parameters.AddWithValue("@nombre", j.Nombre);
        cmd.Parameters.AddWithValue("@fnac", j.FechaNacimiento);
        cmd.Parameters.AddWithValue("@posicion", j.Posicion);
        cmd.Parameters.AddWithValue("@peso", j.Peso);
        cmd.Parameters.AddWithValue("@estatura", j.Estatura);
        cmd.Parameters.AddWithValue("@valor", j.ValorMercado);
        cmd.Parameters.AddWithValue("@id_equipo", j.IdEquipo);
    }

    private static bool ExisteJugadorEnEquipo(SqlConnection conn, string nombre, int idEquipo, int? idJugadorExcluido = null)
    {
        const string sql = @"
            SELECT COUNT(*) FROM Jugador
            WHERE id_equipo = @id_equipo
              AND nombre = @nombre
              AND (@id_jugador_excluido IS NULL OR id_jugador <> @id_jugador_excluido)";

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id_equipo", idEquipo);
        cmd.Parameters.AddWithValue("@nombre", nombre);
        cmd.Parameters.AddWithValue("@id_jugador_excluido", (object?)idJugadorExcluido ?? DBNull.Value);
        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
    }

    private static Jugador MapearJugador(SqlDataReader r) => new()
    {
        IdJugador = r.GetInt32(r.GetOrdinal("id_jugador")),
        Nombre = r.GetString(r.GetOrdinal("nombre")),
        FechaNacimiento = r.GetDateTime(r.GetOrdinal("fecha_nacimiento")),
        Posicion = r.GetString(r.GetOrdinal("posicion")),
        Peso = r.GetDecimal(r.GetOrdinal("peso")),
        Estatura = r.GetDecimal(r.GetOrdinal("estatura")),
        ValorMercado = r.GetDecimal(r.GetOrdinal("valor_mercado")),
        IdEquipo = r.GetInt32(r.GetOrdinal("id_equipo")),
        NombreEquipo = r.GetString(r.GetOrdinal("equipo_nombre")),
        Confederacion = r.GetString(r.GetOrdinal("confederacion")),
        SiglasConf = r.GetString(r.GetOrdinal("confederacion_siglas"))
    };
}
