using Mundial2026.Models;

namespace Mundial2026.Helpers;

/// <summary>
/// Singleton que mantiene el usuario autenticado y el registro activo de bitácora.
/// Accesible desde cualquier parte de la aplicación.
/// </summary>
public sealed class SesionUsuario
{
    // ── Singleton ─────────────────────────────────────────────────────────
    private static SesionUsuario? _instancia;
    public  static SesionUsuario  Instancia => _instancia ??= new SesionUsuario();
    private SesionUsuario() { }
    // ──────────────────────────────────────────────────────────────────────

    public Usuario? UsuarioActual    { get; private set; }
    public int      IdRegistroBitacora { get; private set; }
    public bool     EstaAutenticado  => UsuarioActual != null;

    // Accesos rápidos al rol
    public bool EsAdmin       => UsuarioActual?.EsAdministrador ?? false;
    public bool EsTradicional => UsuarioActual?.EsTradicional   ?? false;
    public bool EsEsporadico  => UsuarioActual?.EsEsporadico    ?? false;

    /// <summary>Inicia la sesión con el usuario autenticado.</summary>
    public void IniciarSesion(Usuario usuario, int idRegistroBitacora)
    {
        UsuarioActual       = usuario;
        IdRegistroBitacora  = idRegistroBitacora;
    }

    /// <summary>Cierra la sesión y limpia los datos.</summary>
    public void CerrarSesion()
    {
        UsuarioActual      = null;
        IdRegistroBitacora = 0;
    }
}
