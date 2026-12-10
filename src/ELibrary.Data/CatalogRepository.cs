using ELibrary.Core;
using ELibrary.Core.Models;
using Oracle.ManagedDataAccess.Client;

namespace ELibrary.Data;

/// <summary>
/// Depozitul catalogului: cautarea cartilor, domeniile si exemplarele unei carti.
/// Un depozit (repository) ascunde SQL-ul: restul aplicatiei lucreaza cu obiecte.
/// Metodele sunt asincrone (Lucrarea 11): ferestrele raman utilizabile cat timp ruleaza interogarea.
/// ConfigureAwait(false): codul de dupa await nu trebuie sa revina pe firul ferestrei,
/// pentru ca aici nu atingem controale.
/// </summary>
public class CatalogRepository(ConnectionFactory database)
{
    // aceeasi transformare ca SearchText.Normalize, facuta de Oracle: litere mari, fara diacritice
    private const string Plain = "TRANSLATE(UPPER({0}), 'ĂÂÎȘȚŞŢÉÈÖÜ', 'AAISTSTEEOU')";

    /// <summary>
    /// Cartile al caror titlu sau autor contine textul (fara diacritice, fara diferente
    /// intre litere mari si mici), optional dintr-un domeniu si din subdomeniile lui.
    /// </summary>
    public async Task<IReadOnlyList<CatalogItem>> SearchAsync(string? text, int? domainId = null,
                                                              CancellationToken cancellationToken = default)
    {
        using OracleConnection connection = await database.OpenAsync(cancellationToken).ConfigureAwait(false);
        using OracleCommand command = connection.CreateCommand();
        command.BindByName = true;   // parametrii se leaga dupa nume, nu dupa pozitie
        command.CommandText = $"""
            SELECT pk_carte, titlu, autori, editura, domeniu, an_aparitie, limba, exemplare, disponibile
            FROM   v_catalog
            WHERE  (:text IS NULL
                    OR {string.Format(Plain, "titlu")} LIKE '%' || :text || '%'
                    OR {string.Format(Plain, "autori")} LIKE '%' || :text || '%')
            AND    (:domeniu IS NULL
                    OR pk_carte IN (SELECT c.pk_carte FROM carti c
                                    WHERE  c.pk_domeniu IN (SELECT pk_domeniu FROM domenii
                                                            START WITH pk_domeniu = :domeniu
                                                            CONNECT BY PRIOR pk_domeniu = pk_domeniu_parinte)))
            ORDER  BY NLSSORT(titlu, 'NLS_SORT=ROMANIAN')
            """;
        command.Parameters.Add("text", OracleDbType.Varchar2).Value = SearchText.Normalize(text).DbValue();
        command.Parameters.Add("domeniu", OracleDbType.Int32).Value = domainId.DbValue();

        var items = new List<CatalogItem>();
        using var reader = (OracleDataReader)await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            items.Add(new CatalogItem(
                BookId: reader.GetInt("pk_carte"),
                Title: reader.GetString("titlu"),
                Authors: reader.GetNullableString("autori") ?? "",
                Publisher: reader.GetNullableString("editura"),
                Domain: reader.GetString("domeniu"),
                Year: reader.GetNullableInt("an_aparitie"),
                Language: reader.GetString("limba"),
                Copies: reader.GetInt("exemplare"),
                Available: reader.GetInt("disponibile")));
        }
        return items;
    }

    /// <summary>Domeniile, in ordinea arborelui (fiecare urmat de subdomeniile lui).</summary>
    public async Task<IReadOnlyList<Domain>> GetDomainsAsync(CancellationToken cancellationToken = default)
    {
        using OracleConnection connection = await database.OpenAsync(cancellationToken).ConfigureAwait(false);
        using OracleCommand command = connection.CreateCommand();
        command.CommandText = """
            SELECT pk_domeniu, denumire, LEVEL AS nivel, pk_domeniu_parinte
            FROM   domenii
            START  WITH pk_domeniu_parinte IS NULL
            CONNECT BY PRIOR pk_domeniu = pk_domeniu_parinte
            ORDER  SIBLINGS BY NLSSORT(denumire, 'NLS_SORT=ROMANIAN')
            """;
        var domains = new List<Domain>();
        using var reader = (OracleDataReader)await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            domains.Add(new Domain(
                reader.GetInt("pk_domeniu"),
                reader.GetString("denumire"),
                reader.GetInt("nivel"),
                reader.GetNullableInt("pk_domeniu_parinte")));
        }
        return domains;
    }

    /// <summary>Exemplarele unei carti, cu informatia daca sunt imprumutate acum.</summary>
    public async Task<IReadOnlyList<Copy>> GetCopiesAsync(int bookId, CancellationToken cancellationToken = default)
    {
        using OracleConnection connection = await database.OpenAsync(cancellationToken).ConfigureAwait(false);
        using OracleCommand command = connection.CreateCommand();
        command.CommandText = """
            SELECT e.pk_exemplar, e.cod_inventar, e.pk_carte, e.data_achizitie, e.pret, e.stare, e.raft,
                   CASE WHEN EXISTS (SELECT 1 FROM imprumuturi i
                                     WHERE  i.pk_exemplar = e.pk_exemplar AND i.data_returnare IS NULL)
                        THEN 1 ELSE 0 END AS imprumutat
            FROM   exemplare e
            WHERE  e.pk_carte = :pk_carte
            ORDER  BY e.cod_inventar
            """;
        command.Parameters.Add("pk_carte", OracleDbType.Int32).Value = bookId;

        var copies = new List<Copy>();
        using var reader = (OracleDataReader)await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            copies.Add(new Copy
            {
                Id = reader.GetInt("pk_exemplar"),
                InventoryCode = reader.GetString("cod_inventar"),
                BookId = reader.GetInt("pk_carte"),
                AcquisitionDate = reader.GetNullableDate("data_achizitie"),
                Price = reader.GetNullableDecimal("pret"),
                State = CopyStates.FromCode(reader.GetString("stare")),
                Shelf = reader.GetNullableString("raft"),
                IsOnLoan = reader.GetInt("imprumutat") == 1
            });
        }
        return copies;
    }
}
