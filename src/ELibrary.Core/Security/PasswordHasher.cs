using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace ELibrary.Core.Security;

/// <summary>
/// Parolele nu se pastreaza niciodata in clar: pastram doar un "hash" PBKDF2 (o functie
/// intr-un singur sens, calculata de multe ori la rand, ca ghicirea sa fie lenta),
/// cu o "sare" aleatoare diferita pentru fiecare parola.
/// Formatul pastrat in baza: PBKDF2-SHA256$iteratii$sare(Base64)$hash(Base64).
/// </summary>
public static class PasswordHasher
{
    public const string Algorithm = "PBKDF2-SHA256";

    /// <summary>Numarul de iteratii recomandat de OWASP pentru PBKDF2 cu SHA-256 (2023).</summary>
    public const int DefaultIterations = 600_000;

    private const int SaltSize = 16;   // octeti
    private const int HashSize = 32;   // octeti (256 de biti)

    /// <summary>
    /// Un hash valid pentru o parola pe care nu o stie nimeni. Il verificam cand utilizatorul
    /// nu exista, ca raspunsul sa dureze la fel si sa nu tradeze care nume de utilizator exista.
    /// </summary>
    public static readonly string DummyHash = Hash(Guid.NewGuid().ToString());

    /// <summary>Hash-ul unei parole noi, cu o sare aleatoare.</summary>
    public static string Hash(string password) =>
        Hash(password, RandomNumberGenerator.GetBytes(SaltSize), DefaultIterations);

    /// <summary>Hash-ul cu o sare si un numar de iteratii date (pentru teste si exemple).</summary>
    public static string Hash(string password, byte[] salt, int iterations)
    {
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(password), salt, iterations,
                                                HashAlgorithmName.SHA256, HashSize);
        return string.Join('$', Algorithm, iterations.ToString(CultureInfo.InvariantCulture),
                           Convert.ToBase64String(salt), Convert.ToBase64String(hash));
    }

    /// <summary>
    /// Verifica parola: recalculeaza hash-ul cu sarea si iteratiile pastrate si il compara
    /// cu cel pastrat. Un text pastrat in alt format nu se potriveste cu nicio parola.
    /// </summary>
    public static bool Verify(string password, string stored)
    {
        string[] parts = stored.Split('$');
        if (parts.Length != 4 || parts[0] != Algorithm ||
            !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out int iterations) || iterations <= 0)
        {
            return false;
        }
        byte[] salt, expected;
        try
        {
            salt = Convert.FromBase64String(parts[2]);
            expected = Convert.FromBase64String(parts[3]);
        }
        catch (FormatException)
        {
            return false;
        }
        byte[] actual = Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(password), salt, iterations,
                                                  HashAlgorithmName.SHA256, expected.Length);
        // comparatie in timp constant: nu se opreste la primul octet diferit, deci durata
        // nu spune cati octeti de la inceput se potrivesc
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }
}
