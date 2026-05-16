namespace Mundial2026.Models;

public class Estadio
{
    public int    IdEstadio      { get; set; }
    public string Nombre         { get; set; } = string.Empty;
    public int    Capacidad      { get; set; }
    public int    IdCiudad       { get; set; }
    public string NombreCiudad   { get; set; } = string.Empty;
    public string PaisAnfitrion  { get; set; } = string.Empty;

    public override string ToString() => Nombre;
}
