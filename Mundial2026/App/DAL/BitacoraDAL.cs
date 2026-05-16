using Microsoft.Data.SqlClient;
using Mundial2026.Helpers;
using Mundial2026.Models;

namespace Mundial2026.DAL;

public class BitacoraDAL
{
    /// <summary>Registra el ingreso del usuario y devuelve el id_registro.</summary>
    public int RegistrarIngreso(int idUsuario)
    {
        using var conn = ConexionDB.ObtenerConexion();
        using var cmd  = new SqlCommand("sp_registrar_ingreso", conn)
        {
            CommandType = System.Data.CommandType.StoredProcedure
        };
        cmd.Parameters.AddWithValue("@id_usuario", idUsuario);
        var result = cmd.ExecuteScalar();
        return Convert.ToInt32(result);
    }

    /// <summary>Actualiza la hora de salida del registro activo.</summary>
    public void RegistrarSalida(int idRegistro)
    {
        using var conn = ConexionDB.ObtenerConexion();
        using var cmd  = new SqlCommand("sp_registrar_salida", conn)
        {
            CommandType = System.Data.CommandType.StoredProcedure
        };
        cmd.Parameters.AddWithValue("@id_registro", idRegistro);
        cmd.ExecuteNonQuery();
    }

    /// <summary>Reporte: usuarios que ingresaron/salieron en un rango de fecha-hora.</summary>
    public List<Bitacora> ObtenerPorRango(DateTime fechaInicio, DateTime fechaFin)
    {
        var lista = new List<Bitacora>();
        using var conn = ConexionDB.ObtenerConexion();
        using var cmd  = new SqlCommand("sp_reporte_bitacora", conn)
        {
            CommandType = System.Data.CommandType.StoredProcedure
        };
        cmd.Parameters.AddWithValue("@fecha_inicio", fechaInicio);
        cmd.Parameters.AddWithValue("@fecha_fin",    fechaFin);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            lista.Add(new Bitacora
            {
                NombreUsuario    = reader.GetString(reader.GetOrdinal("nombre_usuario")),
                TipoUsuario      = reader.GetString(reader.GetOrdinal("tipo_usuario")),
                FechaHoraIngreso = reader.GetDateTime(reader.GetOrdinal("fecha_hora_ingreso")),
                FechaHoraSalida  = reader.IsDBNull(reader.GetOrdinal("fecha_hora_salida"))
                                   ? null
                                   : reader.GetDateTime(reader.GetOrdinal("fecha_hora_salida")),
                DuracionMinutos  = reader.IsDBNull(reader.GetOrdinal("duracion_minutos"))
                                   ? null
                                   : reader.GetInt32(reader.GetOrdinal("duracion_minutos"))
            });
        }
        return lista;
    }
}
