using ELibrary.Data;
using Oracle.ManagedDataAccess.Client;

namespace ELibrary.Tests.Data;

/// <summary>Testele de integrare ale Lucrarii 3: conexiunea la baza de test.</summary>
[Collection("Baza")]
public class ConnectionTests
{
    [DbFact]
    public void Open_ConnectsAsTheTeamAccount()
    {
        using OracleConnection connection = TestDatabase.Factory.Open();

        Assert.Equal(System.Data.ConnectionState.Open, connection.State);
        Assert.StartsWith("21.", connection.ServerVersion);
    }

    [DbFact]
    public async Task DatabaseInfo_ReadsUserServiceAndBookCount()
    {
        DatabaseInfo info = await DatabaseInfo.ReadAsync(TestDatabase.Factory);

        Assert.Equal("BIB_6403_1", info.User);
        Assert.Equal("xepdb1", info.Service, ignoreCase: true);
        Assert.Equal(29, info.BookCount);
    }

    [DbFact]
    public void WrongPort_GivesAClearMessage()
    {
        var builder = new OracleConnectionStringBuilder(TestDatabase.ConnectionString)
        {
            DataSource = "localhost:1/XEPDB1",   // pe portul 1 nu asculta niciun server
            ConnectionTimeout = 5
        };

        var ex = Assert.ThrowsAny<Exception>(() => new ConnectionFactory(builder.ConnectionString).Open());

        Assert.Contains("nu răspunde", DatabaseErrors.Describe(ex));
    }
}
