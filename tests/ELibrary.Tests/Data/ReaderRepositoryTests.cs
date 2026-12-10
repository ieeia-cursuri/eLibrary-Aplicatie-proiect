using ELibrary.Core.Models;
using ELibrary.Data;
using Oracle.ManagedDataAccess.Client;

namespace ELibrary.Tests.Data;

/// <summary>
/// Testele Lucrarii 6: lista cititorilor, adaugarea, modificarea, stergerea si erorile.
/// Testele care scriu in baza folosesc un e-mail unic si sterg la final ce au adaugat.
/// </summary>
[Collection("Baza")]
public class ReaderRepositoryTests
{
    private readonly ReaderRepository _readers = new(TestDatabase.Factory);

    private static Reader NewReader() => new()
    {
        LastName = "  Testescu ",
        FirstName = "Ana",
        Email = $"test.{Guid.NewGuid():N}@exemplu.ro",
        Phone = "   ",
        BirthDate = new DateTime(2004, 5, 6),
        EnrollmentDate = new DateTime(2026, 12, 1),
        CategoryId = 1
    };

    [DbFact]
    public void GetCategories_ReturnsTheFourCategories()
    {
        var categories = _readers.GetCategories();

        Assert.Equal(["Student", "Cadru didactic", "Personal", "Extern"], categories.Select(c => c.Name));
        Assert.Equal(3, categories[0].MaxLoans);
        Assert.Equal(14, categories[0].LoanDays);
        Assert.Equal(1.00m, categories[3].PenaltyPerDay);
    }

    [DbFact]
    public void Search_ByDefault_ReturnsOnlyActiveReaders()
    {
        Assert.Equal(17, _readers.Search(null).Count);
        Assert.Equal(18, _readers.Search(null, includeInactive: true).Count);
        Assert.DoesNotContain(_readers.Search("nistor"), r => r.LastName == "Nistor");   // Nistor Diana este inactiva
    }

    [DbFact]
    public void Search_ByName_IgnoresDiacritics()
    {
        ReaderRow row = Assert.Single(_readers.Search("stefan"));
        Assert.Equal("Barbu Ștefan", row.FullName);
        Assert.Equal("Student", row.Category);
    }

    [DbFact]
    public void GetById_ReadsTheReader_OrNull()
    {
        Reader? reader = _readers.GetById(1);

        Assert.NotNull(reader);
        Assert.Equal("Popescu Andrei", reader.FullName);
        Assert.Equal("andrei.popescu@exemplu.ro", reader.Email);
        Assert.Equal(new DateTime(2004, 3, 15), reader.BirthDate);
        Assert.Null(_readers.GetById(999_999));
    }

    [DbFact]
    public void Insert_Update_Delete_RoundTrip()
    {
        Reader reader = NewReader();
        int id = _readers.Insert(reader);
        try
        {
            // INSERT: cheia vine din baza, textele sunt curatate, campurile goale devin NULL
            Assert.True(id > 18);
            Reader saved = _readers.GetById(id)!;
            Assert.Equal("Testescu", saved.LastName);
            Assert.Null(saved.Phone);
            Assert.True(saved.IsActive);

            // UPDATE
            saved.Phone = "0740 000 000";
            saved.IsActive = false;
            Assert.True(_readers.Update(saved));
            Reader updated = _readers.GetById(id)!;
            Assert.Equal("0740 000 000", updated.Phone);
            Assert.False(updated.IsActive);
        }
        finally
        {
            // DELETE: cititorul nou nu are imprumuturi, deci se poate sterge
            Assert.True(_readers.Delete(id));
        }
        Assert.Null(_readers.GetById(id));
        Assert.False(_readers.Delete(id));   // a doua oara nu mai exista
    }

    [DbFact]
    public void Insert_DuplicateEmail_IsRejectedByTheUniqueConstraint()
    {
        Reader reader = NewReader();
        reader.Email = "andrei.popescu@exemplu.ro";   // e-mailul lui Popescu Andrei

        var ex = Assert.Throws<OracleException>(() => _readers.Insert(reader));

        Assert.Equal(1, ex.Number);                                   // ORA-00001
        Assert.Equal("UK_CITITORI_EMAIL", DatabaseErrors.ConstraintName(ex));
        Assert.Equal("Există deja un cititor cu această adresă de e-mail.", DatabaseErrors.Describe(ex));
    }

    [DbFact]
    public void Delete_ReaderWithLoans_IsRejectedByTheForeignKey()
    {
        // Ionescu Maria (2) are 12 imprumuturi si nicio rezervare
        var ex = Assert.Throws<OracleException>(() => _readers.Delete(2));

        Assert.Equal(2292, ex.Number);                                // ORA-02292
        Assert.Equal("FK_IMPRUMUTURI_CITITOR", DatabaseErrors.ConstraintName(ex));
        Assert.NotNull(_readers.GetById(2));                          // cititorul a ramas
    }

    [DbFact]
    public void Update_MissingReader_ReturnsFalse()
    {
        Reader reader = NewReader();
        reader.Id = 999_999;
        Assert.False(_readers.Update(reader));
    }
}
