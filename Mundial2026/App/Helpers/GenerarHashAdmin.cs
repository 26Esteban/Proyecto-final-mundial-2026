// =====================================================================
// UTILIDAD: Genera el hash SHA-256 de una contraseña y lo muestra.
// Ejecuta este método UNA VEZ para obtener el hash del admin,
// luego actualiza la BD con ese valor.
//
// Cómo usarlo:
//   1. Agrega una llamada a GenerarHashAdmin.Mostrar() en Program.cs
//   2. Copia el hash que aparece en el MessageBox
//   3. Ejecuta: UPDATE Usuario SET contrasena_hash = '<hash>' WHERE nombre_usuario = 'admin'
//   4. Elimina la llamada de Program.cs
// =====================================================================

using Mundial2026.Helpers;

namespace Mundial2026.Helpers;

public static class GenerarHashAdmin
{
    /// <summary>
    /// Muestra en un MessageBox el hash SHA-256 de las contraseñas de prueba.
    /// Úsalo solo durante el setup inicial.
    /// </summary>
    public static void Mostrar()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("=== HASHES SHA-256 PARA LA BASE DE DATOS ===\n");

        var contrasenas = new[]
        {
            ("admin",      "1111"),
            ("usuario1",   "0000"),
            ("visitante1", "2222")
        };

        foreach (var (usuario, pass) in contrasenas)
        {
            string hash = Seguridad.HashearContrasena(pass);
            sb.AppendLine($"Usuario : {usuario}");
            sb.AppendLine($"Password: {pass}");
            sb.AppendLine($"Hash    : {hash}");
            sb.AppendLine();
        }

        sb.AppendLine("Copia estos hashes y ejecuta en SSMS:");
        sb.AppendLine("UPDATE Usuario SET contrasena_hash = '<hash>' WHERE nombre_usuario = '<usuario>';");

        MessageBox.Show(sb.ToString(), "Hashes para la BD",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
