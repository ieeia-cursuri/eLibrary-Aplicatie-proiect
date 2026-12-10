using System.Globalization;

namespace ELibrary.App;

/// <summary>
/// Cultura aplicatiei: romana, oricare ar fi setarile Windows ale calculatorului.
/// De ea depind formatele afisate: 79,70 (virgula zecimala), 08.06.2013, ordinea alfabetica.
/// </summary>
public static class AppCulture
{
    public static readonly CultureInfo Romanian = CultureInfo.GetCultureInfo("ro-RO");

    public static void Apply()
    {
        // pentru firul curent si pentru toate firele create de acum inainte
        CultureInfo.DefaultThreadCurrentCulture = Romanian;
        CultureInfo.DefaultThreadCurrentUICulture = Romanian;
        CultureInfo.CurrentCulture = Romanian;
        CultureInfo.CurrentUICulture = Romanian;
    }
}
