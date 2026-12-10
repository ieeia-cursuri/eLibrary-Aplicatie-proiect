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
}
