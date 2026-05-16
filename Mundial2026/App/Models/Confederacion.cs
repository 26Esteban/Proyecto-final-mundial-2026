namespace Mundial2026.Models;

public class Confederacion
{
    public int    IdConfederacion { get; set; }
    public string Nombre         { get; set; } = string.Empty;
    public string Siglas         { get; set; } = string.Empty;

    // Para mostrar en ComboBox
    public override string ToString() => $"{Siglas} - {Nombre}";
}
