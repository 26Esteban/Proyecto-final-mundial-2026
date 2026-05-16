namespace Mundial2026.Models;

public class Partido
{
    public int      IdPartido          { get; set; }
    public DateTime FechaHora          { get; set; }
    public int      IdEstadio          { get; set; }
    public string   NombreEstadio      { get; set; } = string.Empty;
    public string   Ciudad             { get; set; } = string.Empty;
    public string   PaisAnfitrion      { get; set; } = string.Empty;
    public int      IdGrupo            { get; set; }
    public string   NombreGrupo        { get; set; } = string.Empty;
    public int      IdEquipoLocal      { get; set; }
    public string   NombreEquipoLocal  { get; set; } = string.Empty;
    public int      IdEquipoVisitante  { get; set; }
    public string   NombreEquipoVisitante { get; set; } = string.Empty;
    public int      GolesLocal         { get; set; }
    public int      GolesVisitante     { get; set; }
}
