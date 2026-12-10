namespace ELibrary.Core;

/// <summary>
/// "Ultima cerere castiga": fiecare operatie noua (de exemplu o cautare) o anuleaza pe cea
/// anterioara, daca aceea nu s-a terminat inca. Rezultatul unei cautari vechi, sosit dupa
/// cel al unei cautari noi, nu mai poate suprascrie lista afisata.
/// </summary>
public sealed class LatestOperation : IDisposable
{
    private CancellationTokenSource? _current;

    /// <summary>Anuleaza operatia in curs si intoarce token-ul pentru operatia noua.</summary>
    public CancellationToken Start()
    {
        Cancel();
        _current = new CancellationTokenSource();
        return _current.Token;
    }

    /// <summary>Anuleaza operatia in curs (de exemplu, la inchiderea ferestrei).</summary>
    public void Cancel()
    {
        if (_current is null) return;
        _current.Cancel();
        _current.Dispose();
        _current = null;
    }

    public void Dispose() => Cancel();
}
