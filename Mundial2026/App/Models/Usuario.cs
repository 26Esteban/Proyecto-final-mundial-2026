namespace Mundial2026.Models;

public class Usuario
{
    public int    IdUsuario      { get; set; }
    public string NombreUsuario  { get; set; } = string.Empty;
    public string ContrasenaHash { get; set; } = string.Empty;
    public string TipoUsuario    { get; set; } = string.Empty; // Administrador | Tradicional | Esporadico
    public DateTime FechaCreacion { get; set; }

    public bool EsAdministrador => TipoUsuario == "Administrador";
    public bool EsTradicional   => TipoUsuario == "Tradicional";
    public bool EsEsporadico    => TipoUsuario == "Esporadico";
}
