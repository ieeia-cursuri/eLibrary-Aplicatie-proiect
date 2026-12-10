namespace ELibrary.Core.Models;

/// <summary>
/// Un domeniu al catalogului (tabela domenii), cu nivelul lui in ierarhie:
/// 1 = domeniu principal (Literatura), 2 = subdomeniu (Roman) etc.
/// </summary>
public record Domain(int Id, string Name, int Level, int? ParentId)
{
    /// <summary>Numele indentat dupa nivel, pentru liste: "    Roman".</summary>
    public string DisplayName => new string(' ', 4 * (Level - 1)) + Name;

    public override string ToString() => DisplayName;
}
