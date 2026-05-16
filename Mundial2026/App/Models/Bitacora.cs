namespace Mundial2026.Models;

public class Bitacora
{
    public int       IdRegistro       { get; set; }
    public int       IdUsuario        { get; set; }
    public string    NombreUsuario    { get; set; } = string.Empty;
    public string    TipoUsuario      { get; set; } = string.Empty;
    public DateTime  FechaHoraIngreso { get; set; }
    public DateTime? FechaHoraSalida  { get; set; }
    public int?      DuracionMinutos  { get; set; }
}
