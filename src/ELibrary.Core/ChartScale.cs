namespace ELibrary.Core;

/// <summary>
/// Scara axei verticale a unui grafic: un pas "rotund" (1, 2 sau 5 inmultit cu o putere a lui 10)
/// si o valoare maxima multiplu al pasului, ca liniile ajutatoare sa aiba valori usor de citit.
/// </summary>
public static class ChartScale
{
    public static (double Max, double Step) Nice(double maxValue, int targetSteps = 5)
    {
        if (maxValue <= 0) return (1, 1);
        double raw = maxValue / targetSteps;
        double magnitude = Math.Pow(10, Math.Floor(Math.Log10(raw)));
        double normalized = raw / magnitude;                     // intre 1 si 10
        double step = (normalized <= 1 ? 1 : normalized <= 2 ? 2 : normalized <= 5 ? 5 : 10) * magnitude;
        return (Math.Ceiling(maxValue / step) * step, step);
    }
}
