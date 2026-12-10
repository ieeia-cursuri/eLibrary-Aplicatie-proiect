using ELibrary.Data;

namespace ELibrary.Tests.Data;

/// <summary>Traducerea erorilor de conexiune (fara baza de date).</summary>
public class DatabaseErrorsTests
{
    [Fact]
    public void OracleCode_IsTakenFromTheInnermostException()
    {
        // asa raporteaza ODP.NET un port gresit: ORA-50201, cu cauza ORA-12541 in interior
        var ex = new Exception("ORA-50201: Oracle Communication: Failed to connect to server",
                     new Exception("ORA-12541: Cannot connect. No listener at host ::1 port 1599."));

        Assert.Equal(12541, DatabaseErrors.OracleCode(ex));
        Assert.Contains("nu răspunde", DatabaseErrors.Describe(ex));
    }

    [Fact]
    public void Describe_RefusedConnectionOnLinux()
    {
        // pe Linux (GitHub Actions), ODP.NET raporteaza portul gresit cu ORA-50232, nu cu ORA-12541
        var ex = new Exception("ORA-50201: Oracle Communication: Failed to connect to server",
                     new Exception("ORA-50232: ORA-50232: Network Transport"));

        Assert.Equal(50232, DatabaseErrors.OracleCode(ex));
        Assert.Contains("nu răspunde", DatabaseErrors.Describe(ex));
    }

    [Fact]
    public void Describe_UnknownService()
    {
        var ex = new Exception("ORA-50201", new Exception("ORA-12514: Cannot connect to database. Service XEPDB9 is not registered"));
        Assert.Contains("XEPDB1", DatabaseErrors.Describe(ex));
    }

    [Fact]
    public void Describe_NonOracleError_KeepsTheMessage()
    {
        Assert.Null(DatabaseErrors.OracleCode(new TimeoutException("prea lent")));
        Assert.Equal("prea lent", DatabaseErrors.Describe(new TimeoutException("prea lent")));
    }

    // mesajele de mai jos sunt cele trimise de Oracle 21c (Lucrarea 6)
    [Theory]
    [InlineData("ORA-00001: unique constraint (BIB_6403_1.UK_CITITORI_EMAIL) violated", "UK_CITITORI_EMAIL")]
    [InlineData("ORA-02292: integrity constraint (BIB_6403_1.FK_IMPRUMUTURI_CITITOR) violated - child record found", "FK_IMPRUMUTURI_CITITOR")]
    [InlineData("ORA-12541: Cannot connect. No listener at host ::1 port 1599.", null)]
    public void ConstraintName_IsReadFromTheMessage(string message, string? expected)
    {
        Assert.Equal(expected, DatabaseErrors.ConstraintName(new Exception(message)));
    }

    [Fact]
    public void Describe_KnownConstraint_HasItsOwnMessage()
    {
        var ex = new Exception("ORA-02292: integrity constraint (BIB_6403_1.FK_IMPRUMUTURI_CITITOR) violated - child record found");
        Assert.Equal("Cititorul are împrumuturi înregistrate și nu poate fi șters. Îl puteți marca inactiv.",
            DatabaseErrors.Describe(ex));
    }

    [Fact]
    public void Describe_UnknownConstraint_NamesIt()
    {
        var ex = new Exception("ORA-00001: unique constraint (BIB_6403_1.UK_DOMENII_COD) violated");
        Assert.Equal("Valoarea există deja (constrângerea UK_DOMENII_COD).", DatabaseErrors.Describe(ex));
    }
}
