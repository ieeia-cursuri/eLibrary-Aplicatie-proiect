using System.Runtime.CompilerServices;
using ELibrary.Data;

namespace ELibrary.Tests;

/// <summary>
/// Baza de test: sirul de conexiune vine din variabila de mediu
/// ELIB_ConnectionStrings__Biblioteca, setata de tests/ruleaza.ps1 (containerul
/// elib-app-test, portul 1524). Fara ea, testele de integrare sunt sarite.
/// </summary>
public static class TestDatabase
{
    public const string Variable = "ELIB_ConnectionStrings__Biblioteca";

    public static string? ConnectionString { get; } = Environment.GetEnvironmentVariable(Variable);

    public static bool IsConfigured => !string.IsNullOrWhiteSpace(ConnectionString);

    public static ConnectionFactory Factory => new(ConnectionString
        ?? throw new InvalidOperationException($"Lipseste variabila {Variable}."));

    /// <summary>
    /// Ruleaza direct o comanda SQL pe baza de test; o folosesc testele ca sa refaca
    /// datele modificate (de exemplu, sa stearga un imprumut adaugat de test).
    /// </summary>
    public static int Execute(string sql, params (string Name, object Value)[] parameters)
    {
        using var connection = Factory.Open();
        using var command = connection.CreateCommand();
        command.BindByName = true;
        command.CommandText = sql;
        foreach (var (name, value) in parameters) command.Parameters.Add(name, value);
        return command.ExecuteNonQuery();
    }

    /// <summary>O singura valoare citita din baza de test (de exemplu, un COUNT).</summary>
    public static object? Scalar(string sql, params (string Name, object Value)[] parameters)
    {
        using var connection = Factory.Open();
        using var command = connection.CreateCommand();
        command.BindByName = true;
        command.CommandText = sql;
        foreach (var (name, value) in parameters) command.Parameters.Add(name, value);
        return command.ExecuteScalar();
    }

    public const string SkipReason =
        "Nu exista baza de test: rulati tests/ruleaza.ps1 sau setati variabila " + Variable + ".";
}

/// <summary>Un test care are nevoie de Oracle: este sarit daca baza de test lipseste.</summary>
public sealed class DbFactAttribute : FactAttribute
{
    public DbFactAttribute([CallerFilePath] string? sourceFilePath = null, [CallerLineNumber] int sourceLineNumber = -1)
        : base(sourceFilePath, sourceLineNumber)
    {
        if (!TestDatabase.IsConfigured) Skip = TestDatabase.SkipReason;
    }
}

/// <summary>O teorie care are nevoie de Oracle.</summary>
public sealed class DbTheoryAttribute : TheoryAttribute
{
    public DbTheoryAttribute([CallerFilePath] string? sourceFilePath = null, [CallerLineNumber] int sourceLineNumber = -1)
        : base(sourceFilePath, sourceLineNumber)
    {
        if (!TestDatabase.IsConfigured) Skip = TestDatabase.SkipReason;
    }
}

/// <summary>
/// Testele cu baza de date ruleaza unul dupa altul (nu in paralel), pentru ca
/// unele modifica date: clasele lor au atributul [Collection("Baza")].
/// </summary>
[CollectionDefinition("Baza", DisableParallelization = true)]
public class DatabaseCollection;
