using Microsoft.Data.SqlClient;
using Mundial2026.Helpers;
using Mundial2026.Models;

namespace Mundial2026.DAL;

public class UsuarioDAL
{
    /// <summary>Busca un usuario por nombre y devuelve sus datos (sin verificar contraseña).</summary>
    public Usuario? ObtenerPorNombre(string nombreUsuario)
    {
        using var conn = ConexionDB.ObtenerConexion();
        using var cmd  = new SqlCommand("sp_login", conn)
        {
            CommandType = System.Data.CommandType.StoredProcedure
        };
        cmd.Parameters.AddWithValue("@nombre_usuario", nombreUsuario);

        using var reader = cmd.ExecuteReader();
        if (!reader.Read()) return null;

        return new Usuario
        {
            IdUsuario      = reader.GetInt32(reader.GetOrdinal("id_usuario")),
            NombreUsuario  = reader.GetString(reader.GetOrdinal("nombre_usuario")),
            ContrasenaHash = reader.GetString(reader.GetOrdinal("contrasena_hash")),
            TipoUsuario    = reader.GetString(reader.GetOrdinal("tipo_usuario"))
        };
    }

    /// <summary>Crea un nuevo usuario. Solo el Administrador puede llamar esto.</summary>
    public int Crear(string nombreUsuario, string contrasenaPlana, string tipoUsuario)
    {
        string hash = Seguridad.HashearContrasena(contrasenaPlana);

        using var conn = ConexionDB.ObtenerConexion();
        using var cmd  = new SqlCommand("sp_crear_usuario", conn)
        {
            CommandType = System.Data.CommandType.StoredProcedure
        };
        cmd.Parameters.AddWithValue("@nombre_usuario",  nombreUsuario);
        cmd.Parameters.AddWithValue("@contrasena_hash", hash);
        cmd.Parameters.AddWithValue("@tipo_usuario",    tipoUsuario);

        var result = cmd.ExecuteScalar();
        return Convert.ToInt32(result);
    }

    /// <summary>Lista todos los usuarios (para el módulo de administración).</summary>
    public List<Usuario> ListarTodos()
    {
        var lista = new List<Usuario>();
        using var conn = ConexionDB.ObtenerConexion();
        using var cmd  = new SqlCommand("sp_listar_usuarios", conn)
        {
            CommandType = System.Data.CommandType.StoredProcedure
        };
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            lista.Add(new Usuario
            {
                IdUsuario     = reader.GetInt32(reader.GetOrdinal("id_usuario")),
                NombreUsuario = reader.GetString(reader.GetOrdinal("nombre_usuario")),
                TipoUsuario   = reader.GetString(reader.GetOrdinal("tipo_usuario")),
                FechaCreacion = reader.GetDateTime(reader.GetOrdinal("fecha_creacion"))
            });
        }
        return lista;
    }

    /// <summary>Elimina un usuario por ID.</summary>
    public void Eliminar(int idUsuario)
    {
        using var conn = ConexionDB.ObtenerConexion();
        using var cmd  = new SqlCommand("sp_eliminar_usuario", conn)
        {
            CommandType = System.Data.CommandType.StoredProcedure
        };
        cmd.Parameters.AddWithValue("@id_usuario", idUsuario);
        cmd.ExecuteNonQuery();
    }
}
