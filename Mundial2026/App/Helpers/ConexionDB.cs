using Microsoft.Data.SqlClient;

namespace Mundial2026.Helpers;

/// <summary>
/// Provee la cadena de conexión y una fábrica de SqlConnection.
/// Cambia solo Server y Database si tu instancia SQL Server es diferente.
/// </summary>
public static class ConexionDB
{
    // ── Ajusta estos valores según tu entorno ──────────────────────────────
    private static readonly string Server =
        Environment.GetEnvironmentVariable("MUNDIAL2026_DB_SERVER")?.Trim() ?? @"localhost\SQLEXPRESS";
    private static readonly string Database =
        Environment.GetEnvironmentVariable("MUNDIAL2026_DB_NAME")?.Trim() ?? "Mundial2026";
    private static readonly string? ConnStrOverride =
        Environment.GetEnvironmentVariable("MUNDIAL2026_DB_CONNSTR")?.Trim();

    private static string ConnStr
    {
        get
        {
            if (!string.IsNullOrEmpty(ConnStrOverride))
            {
                return ConnStrOverride;
            }

            return $"Server={Server};Database={Database};Trusted_Connection=True;TrustServerCertificate=True;";
        }
    }
    // ──────────────────────────────────────────────────────────────────────

    /// <summary>Devuelve una conexión abierta lista para usar.</summary>
    public static SqlConnection ObtenerConexion()
    {
        var conn = new SqlConnection(ConnStr);
        conn.Open();
        return conn;
    }

    /// <summary>Verifica que la conexión a la BD funcione.</summary>
    public static bool ProbarConexion(out string mensaje)
    {
        try
        {
            using var conn = ObtenerConexion();
            mensaje = $"Conexión exitosa. Server={Server};Database={Database}";
            return true;
        }
        catch (Exception ex)
        {
            mensaje = $"Error de conexión ({Server}/{Database}): {ex.Message}";
            if (!string.IsNullOrEmpty(ConnStrOverride))
            {
                mensaje += " (Usando MUNDIAL2026_DB_CONNSTR)";
            }
            return false;
        }
    }
}
