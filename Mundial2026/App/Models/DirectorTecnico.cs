namespace Mundial2026.Models;

public class DirectorTecnico
{
    public int      IdDt            { get; set; }
    public string   Nombre          { get; set; } = string.Empty;
    public string   Nacionalidad    { get; set; } = string.Empty;
    public DateTime FechaNacimiento { get; set; }
    public int      IdEquipo        { get; set; }
    public string   NombreEquipo    { get; set; } = string.Empty;

    public int Edad => CalcularEdad(FechaNacimiento);

    private static int CalcularEdad(DateTime fechaNac)
    {
        var hoy = DateTime.Today;
        int edad = hoy.Year - fechaNac.Year;
        if (fechaNac.Date > hoy.AddYears(-edad)) edad--;
        return edad;
    }

    public override string ToString() => Nombre;
}
