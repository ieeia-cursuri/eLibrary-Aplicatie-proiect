using Oracle.ManagedDataAccess.Client;

namespace ELibrary.Data;

/// <summary>
/// Citirea coloanelor dupa nume, cu valorile NULL transformate in null.
/// Oracle intoarce NUMBER ca decimal; il convertim la tipul cerut.
/// </summary>
public static class DataReaderExtensions
{
    public static string GetString(this OracleDataReader reader, string column) =>
        reader.GetString(reader.GetOrdinal(column));

    public static string? GetNullableString(this OracleDataReader reader, string column)
    {
        int i = reader.GetOrdinal(column);
        return reader.IsDBNull(i) ? null : reader.GetString(i);
    }

    public static int GetInt(this OracleDataReader reader, string column) =>
        Convert.ToInt32(reader.GetDecimal(reader.GetOrdinal(column)));

    public static int? GetNullableInt(this OracleDataReader reader, string column)
    {
        int i = reader.GetOrdinal(column);
        return reader.IsDBNull(i) ? null : Convert.ToInt32(reader.GetDecimal(i));
    }

    public static decimal? GetNullableDecimal(this OracleDataReader reader, string column)
    {
        int i = reader.GetOrdinal(column);
        return reader.IsDBNull(i) ? null : reader.GetDecimal(i);
    }

    public static DateTime GetDate(this OracleDataReader reader, string column) =>
        reader.GetDateTime(reader.GetOrdinal(column));

    public static DateTime? GetNullableDate(this OracleDataReader reader, string column)
    {
        int i = reader.GetOrdinal(column);
        return reader.IsDBNull(i) ? null : reader.GetDateTime(i);
    }

    /// <summary>Valoarea pentru un parametru: null devine DBNull.Value (NULL in SQL).</summary>
    public static object DbValue(this object? value) => value ?? DBNull.Value;
}
