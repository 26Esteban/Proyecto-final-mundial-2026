namespace Mundial2026.Models;

public class Equipo
{
    public int     IdEquipo          { get; set; }
    public string  Nombre            { get; set; } = string.Empty;
    public string  Pais              { get; set; } = string.Empty;
    public decimal ValorTotalEquipo  { get; set; }
    public int     IdConfederacion   { get; set; }
    public string  NombreConfederacion { get; set; } = string.Empty;
    public string  SiglasConfederacion { get; set; } = string.Empty;

    public override string ToString() => Nombre;
}
