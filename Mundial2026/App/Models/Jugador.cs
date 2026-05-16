namespace Mundial2026.Models;

public class Jugador
{
    public int      IdJugador       { get; set; }
    public string   Nombre          { get; set; } = string.Empty;
    public DateTime FechaNacimiento { get; set; }
    public string   Posicion        { get; set; } = string.Empty;
    public decimal  Peso            { get; set; }
    public decimal  Estatura        { get; set; }
    public decimal  ValorMercado    { get; set; }
    public int      IdEquipo        { get; set; }
    public string   NombreEquipo    { get; set; } = string.Empty;
    public string   Confederacion   { get; set; } = string.Empty;
    public string   SiglasConf      { get; set; } = string.Empty;

    public int Edad
    {
        get
        {
            var hoy = DateTime.Today;
            int edad = hoy.Year - FechaNacimiento.Year;
            if (FechaNacimiento.Date > hoy.AddYears(-edad)) edad--;
            return edad;
        }
    }

    public override string ToString() => Nombre;
}
