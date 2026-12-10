using ELibrary.Core.Models;
using Oracle.ManagedDataAccess.Client;

namespace ELibrary.Data;

/// <summary>Rapoartele: raportul lunar din vederea v_raport_lunar (eLibrary DB, solutia 13.15).</summary>
public class ReportRepository(ConnectionFactory database)
{
    /// <summary>
    /// Lunile din intervalul dat (inclusiv capetele), in ordine cronologica. Lunile au forma
    /// "YYYY-MM", deci comparatia ca text da aceeasi ordine ca a datelor.
    /// </summary>
    public async Task<IReadOnlyList<MonthlyReport>> GetMonthlyReportAsync(string? fromMonth = null, string? toMonth = null,
                                                                          CancellationToken cancellationToken = default)
    {
        using OracleConnection connection = await database.OpenAsync(cancellationToken).ConfigureAwait(false);
        using OracleCommand command = connection.CreateCommand();
        command.BindByName = true;
        command.CommandText = """
            SELECT luna, nr_imprumuturi, nr_cititori, returnari_intarziate, penalitati_emise, penalitati_incasate
            FROM   v_raport_lunar
            WHERE  (:de IS NULL OR luna >= :de)
            AND    (:la IS NULL OR luna <= :la)
            ORDER  BY luna
            """;
        command.Parameters.Add("de", OracleDbType.Varchar2).Value = fromMonth.DbValue();
        command.Parameters.Add("la", OracleDbType.Varchar2).Value = toMonth.DbValue();

        var months = new List<MonthlyReport>();
        using var reader = (OracleDataReader)await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            months.Add(new MonthlyReport(
                reader.GetString("luna"),
                reader.GetInt("nr_imprumuturi"),
                reader.GetInt("nr_cititori"),
                reader.GetInt("returnari_intarziate"),
                reader.GetNullableDecimal("penalitati_emise") ?? 0,
                reader.GetNullableDecimal("penalitati_incasate") ?? 0));
        }
        return months;
    }

    /// <summary>Anii pentru care exista date, pentru lista perioadelor.</summary>
    public async Task<IReadOnlyList<int>> GetYearsAsync(CancellationToken cancellationToken = default)
    {
        using OracleConnection connection = await database.OpenAsync(cancellationToken).ConfigureAwait(false);
        using OracleCommand command = connection.CreateCommand();
        command.CommandText = "SELECT DISTINCT TO_NUMBER(SUBSTR(luna, 1, 4)) AS an FROM v_raport_lunar ORDER BY an";
        var years = new List<int>();
        using var reader = (OracleDataReader)await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false)) years.Add(reader.GetInt("an"));
        return years;
    }
}
