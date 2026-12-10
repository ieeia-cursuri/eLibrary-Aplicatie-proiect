namespace ELibrary.Core.Models;

/// <summary>Un cititor inscris la biblioteca (tabela cititori).</summary>
public class Reader
{
    public int Id { get; set; }
    public string LastName { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public DateTime? BirthDate { get; set; }
    public DateTime EnrollmentDate { get; set; } = DateTime.Today;
    public int CategoryId { get; set; }

    /// <summary>Cititorul este activ (coloana activ = 'D').</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>"Popescu Andrei": ordinea din listele bibliotecii.</summary>
    public string FullName => $"{LastName} {FirstName}".Trim();

    /// <summary>Varsta in ani impliniti la data data, daca stim data nasterii.</summary>
    public int? AgeOn(DateTime date)
    {
        if (BirthDate is not DateTime birth) return null;
        int age = date.Year - birth.Year;
        if (date.Date < birth.Date.AddYears(age)) age--;   // inca nu si-a serbat ziua anul acesta
        return age;
    }

    public override string ToString() => FullName;
}
