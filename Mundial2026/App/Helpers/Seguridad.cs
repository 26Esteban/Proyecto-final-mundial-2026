using System.Security.Cryptography;
using System.Text;

namespace Mundial2026.Helpers;

/// <summary>
/// Utilidades de seguridad: hashing de contraseñas con SHA-256.
/// No se almacenan contraseñas en texto plano.
/// </summary>
public static class Seguridad
{
    /// <summary>
    /// Genera el hash SHA-256 de una contraseña en texto plano.
    /// Retorna la cadena hexadecimal en minúsculas.
    /// </summary>
    public static string HashearContrasena(string contrasenaPlana)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(contrasenaPlana);

        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(contrasenaPlana));
        var sb = new StringBuilder(64);
        foreach (byte b in bytes)
            sb.Append(b.ToString("x2"));
        return sb.ToString();
    }

    /// <summary>
    /// Verifica si una contraseña en texto plano coincide con el hash almacenado.
    /// </summary>
    public static bool VerificarContrasena(string contrasenaPlana, string hashAlmacenado)
    {
        if (string.IsNullOrWhiteSpace(contrasenaPlana) || string.IsNullOrWhiteSpace(hashAlmacenado))
            return false;

        string hashIngresado = HashearContrasena(contrasenaPlana);
        string hashNormalizado = hashAlmacenado.Trim();

        if (hashNormalizado.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
            hashNormalizado = hashNormalizado.Substring(2);

        return string.Equals(hashIngresado, hashNormalizado, StringComparison.OrdinalIgnoreCase);
    }
}
