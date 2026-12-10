# Lucrarea 4. Citirea datelor: comenzi, parametri, depozite

> [!IMPORTANT]
> **Obiectivele lucrării**
>
> - organizați accesul la date în depozite (*repositories*): clase care ascund SQL-ul;
> - transmiteți valorile prin parametri; înțelegeți atacul SQL injection;
> - transformați liniile citite în obiecte ale modelului, cu valorile `NULL` tratate corect;
> - folosiți din C# vederile și interogările ierarhice construite în eLibrary DB;
> - testați depozitele pe baza de test.

## 4.1 Obiectivul etapei

Scriem primul depozit al aplicației, `CatalogRepository`. El caută cărți după titlu sau autor (fără să conteze diacriticele și literele mari), filtrează după domeniu, cu tot cu subdomenii, citește arborele domeniilor și exemplarele unei cărți. În Lucrarea 5, fereastra catalogului îl va folosi fără să conțină nicio linie de SQL.

## 4.2 Ce trebuie să știi dinainte

> [!NOTE]
> **Înainte de a începe**
>
> Porniți de la `etapa-03`. Recitiți în proiectul eLibrary DB vederea `v_catalog` (Lucrarea 10) și interogările ierarhice cu `CONNECT BY` (Lucrarea 8).

Din Lucrarea 3 folosim `ConnectionFactory`, `OracleCommand` și `OracleDataReader` (secțiunea 3.6), iar din Lucrarea 2 modelele și tipurile care acceptă `null`.

## 4.3 Depozitul: un singur loc pentru SQL

### Teorie

Un **depozit** (*repository*) este o clasă care se ocupă de citirea și salvarea unui tip de date. În interior are comenzi SQL, iar în exterior oferă metode cu nume din domeniul aplicației: `Search`, `GetDomains`, `GetCopies`. Restul aplicației lucrează cu obiecte și nu știe cum arată tabelele. Avantajele:

- o fereastră nu conține SQL, deci se poate schimba fără să atingem interogările (și invers);
- aceeași interogare nu se copiază în mai multe ferestre;
- depozitul se poate testa direct, fără interfață.

Când o interogare este complicată, depozitul folosește o **vedere** din baza de date. Logica stă atunci în SQL, unde o poate folosi orice program, iar comanda din C# rămâne scurtă.

### În proiect

Depozitul primește fabrica de conexiuni prin **constructorul primar** (C# 12), scris direct după numele clasei, în [src/ELibrary.Data/CatalogRepository.cs](../src/ELibrary.Data/CatalogRepository.cs):

```csharp
public class CatalogRepository(ConnectionFactory database)
{
    public IReadOnlyList<CatalogItem> Search(string? text, int? domainId = null) { ... }
    public IReadOnlyList<Domain> GetDomains() { ... }
    public IReadOnlyList<Copy> GetCopies(int bookId) { ... }
}
```

Parametrul `database` este disponibil în toate metodele clasei. Rezultatul căutării este un model nou, din [src/ELibrary.Core/Models/CatalogItem.cs](../src/ELibrary.Core/Models/CatalogItem.cs): o linie din `v_catalog`.

```csharp
public record CatalogItem(
    int BookId,
    string Title,
    string Authors,
    string? Publisher,
    string Domain,
    int? Year,
    string Language,
    int Copies,
    int Available);
```

Metodele întorc `IReadOnlyList<T>`: o listă pe care apelantul o poate parcurge și număra, dar nu o poate modifica.

### Rezultat

Fereastra din Lucrarea 5 va scrie doar:

```csharp
var catalog = new CatalogRepository(database);
IReadOnlyList<CatalogItem> books = catalog.Search("rebreanu");
```

## 4.4 Parametrii comenzii și SQL injection

### Teorie

Valoarea căutată (textul scris de utilizator) se poate pune în comandă în două feluri:

- **lipită în textul SQL** (concatenare): `"... WHERE titlu LIKE '%" + text + "%'"`. Este **greșit**: utilizatorul poate scrie un text care schimbă sensul comenzii. Atacul se numește **SQL injection** și este una dintre cele mai frecvente vulnerabilități ale aplicațiilor;
- **ca parametru** (*bind variable*): comanda conține un loc marcat, `:text`, iar valoarea se trimite separat. Serverul o tratează mereu ca valoare, niciodată ca cod SQL.

Parametrii mai au două avantaje. Oracle compilează o singură dată textul comenzii și îl refolosește pentru orice valoare (*shared pool*), iar tipurile (date, numere, texte cu apostrof) se transmit corect, fără conversii manuale.

### În proiect

Comanda de căutare are doi parametri, `:text` și `:domeniu`, fiecare folosit de două ori:

```csharp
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
```

Câteva detalii:

- `"""..."""` este un **literal brut** (*raw string*, C# 11): textul SQL se scrie pe mai multe rânduri, fără caractere de escape. Cu `$` în față acceptă și expresii între acolade.
- `(:text IS NULL OR ...)` face filtrul opțional: fără text de căutat, condiția este adevărată pentru toate cărțile.
- Un `null` din C# devine `DBNull.Value`, adică `NULL` în SQL. Metoda de extensie `DbValue()`, din [DataReaderExtensions.cs](../src/ELibrary.Data/DataReaderExtensions.cs), face această transformare.
- `START WITH ... CONNECT BY` (eLibrary DB, Lucrarea 8) adună domeniul ales și toate subdomeniile lui: „Literatură” include „Roman”, „Poezie”...
- `NLSSORT(titlu, 'NLS_SORT=ROMANIAN')` ordonează după alfabetul românesc: „Câinele” vine înaintea lui „Crima”, pentru că „â” urmează după „a”.

> [!WARNING]
> **Atenție: `BindByName`**
>
> Implicit, ODP.NET leagă parametrii **după poziție**: primul parametru adăugat merge la primul `:nume` din text, al doilea la al doilea și așa mai departe, oricare ar fi numele. O comandă care folosește același parametru de două ori eșuează. Am încercat o comandă cu `:text` și `:an`, fiecare folosit de două ori, și cu doi parametri adăugați:
>
> ```text
> fara BindByName: ORA-01008: not all variables bound
> cu BindByName: 3
> ```
>
> Puneți `BindByName = true` la orice comandă cu parametri numiți.

### Rezultat

Testul [CatalogRepositoryTests.cs](../tests/ELibrary.Tests/Data/CatalogRepositoryTests.cs) arată ce face concatenarea, pe baza de test:

```csharp
[DbFact]
public void ConcatenatedSql_WouldBeInjectable()
{
    // ASA NU: textul utilizatorului lipit in comanda schimba sensul comenzii
    string input = "' OR 1=1 --";
    using OracleConnection connection = TestDatabase.Factory.Open();
    using OracleCommand command = connection.CreateCommand();
    command.CommandText = "SELECT COUNT(*) FROM v_catalog WHERE titlu LIKE '%" + input + "%'";

    int count = Convert.ToInt32(command.ExecuteScalar());

    Assert.Equal(29, count);   // toate cartile, desi niciun titlu nu contine textul
}

[DbFact]
public void Search_TheParameterIsNeverSqlCode()
{
    // textul cautat ajunge la server ca valoare, nu ca parte din comanda
    Assert.Empty(_catalog.Search("' OR 1=1 --"));
}
```

Prin concatenare, comanda devine `... WHERE titlu LIKE '%' OR 1=1 --%'`: condiția `1=1` este adevărată pentru toate liniile, iar restul este comentariu. Rezultatul are toate cele 29 de cărți. Cu parametru, aceeași intrare este doar un text pe care nu-l conține niciun titlu, deci nu se găsește nimic. Într-o comandă `DELETE` sau la autentificare, prima variantă ar fi o breșă gravă.

## 4.5 Căutarea fără diacritice

### Teorie

Utilizatorii scriu des fără diacritice („morometii”) sau cu altele decât cele din baza de date (ș cu virgulă sau cu sedilă). O căutare prietenoasă compară texte **normalizate**: aceleași litere mari, fără semne diacritice. Transformarea trebuie făcută la fel de ambele părți: pentru textul căutat și pentru coloanele în care căutăm.

În Unicode, o literă cu diacritic se poate **descompune** (forma `FormD`) într-o literă de bază și un semn combinat: „ț” = „t” + virgula de dedesubt. După descompunere, eliminăm semnele (categoria `NonSpacingMark`).

### În proiect

Textul căutat se normalizează în C#, în [src/ELibrary.Core/SearchText.cs](../src/ELibrary.Core/SearchText.cs):

```csharp
public static string? Normalize(string? text)
{
    if (string.IsNullOrWhiteSpace(text)) return null;

    // forma descompusa (FormD) separa litera de semnul diacritic: "ț" = "t" + virgula de dedesubt
    string decomposed = text.Trim().Normalize(NormalizationForm.FormD);
    var sb = new StringBuilder(decomposed.Length);
    foreach (char c in decomposed)
    {
        if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(c);
    }
    return sb.ToString().Normalize(NormalizationForm.FormC).ToUpperInvariant();
}
```

Coloanele se normalizează în SQL, cu `UPPER` și `TRANSLATE`, care înlocuiește fiecare literă din al doilea argument cu litera de pe aceeași poziție din al treilea:

```csharp
// aceeasi transformare ca SearchText.Normalize, facuta de Oracle: litere mari, fara diacritice
private const string Plain = "TRANSLATE(UPPER({0}), 'ĂÂÎȘȚŞŢÉÈÖÜ', 'AAISTSTEEOU')";
```

Normalizarea stă în `Core`, deci are teste unitare (`SearchTextTests`): `"Ştefan"` (cu sedilă) devine `"STEFAN"`, iar `"Saint-Exupéry"` devine `"SAINT-EXUPERY"`.

### Rezultat

Rezultatele căutărilor, obținute cu depozitul pe baza de test (coloanele: titlul, autorii, exemplarele, disponibile):

| Căutarea | Cărțile găsite |
|----|----|
| `Search("rebreanu")` | Ion (3 / 2); Pădurea spânzuraților (2 / 1) |
| `Search("morometii")` | Moromeții (2 / 2) |
| `Search("ion")` | Analiză matematică pentru ingineri (autoare: Mihaela **Ion**escu); Baze de date relaț**ion**ale. Culegere de probleme; Introduct**ion** to Algorithms; Ion; Mașini electrice |
| `Search("ionescu", 3)` | Mașini electrice (domeniul Tehnică) |
| `Search(null, 1)` | 18 cărți din Literatură și subdomeniile ei |
| `Search(null, 10)` | 7 cărți din Informatică (Baze de date + Programare) |
| `Search("' OR 1=1 --")` | nicio carte |

Căutarea după „ion” găsește textul oriunde, și în titlu, și în autori. În Lucrarea 5, utilizatorul îl va vedea imediat, pe măsură ce scrie.

## 4.6 De la linii la obiecte: maparea și valorile NULL

### Teorie

**Maparea** (*mapping*) transformă fiecare linie a rezultatului într-un obiect al modelului. Trei lucruri cer atenție:

- **valorile NULL**: o coloană `NULL` nu se poate citi cu `GetString`/`GetInt32` (apare `InvalidCastException`). Întâi se verifică `IsDBNull(i)`;
- **tipurile Oracle**: `NUMBER` se citește ca `decimal` și se convertește la `int` unde este cazul; `DATE` devine `DateTime`;
- **coloanele după nume**: `GetOrdinal("titlu")` dă poziția coloanei. Codul rămâne corect dacă ordinea coloanelor din `SELECT` se schimbă.

Bibliotecile ORM (*Object-Relational Mapping*), cum sunt Entity Framework sau Dapper, fac maparea automat. În acest îndrumar o scriem de mână, ca să vedem exact ce se întâmplă.

### În proiect

Metodele de extensie din [src/ELibrary.Data/DataReaderExtensions.cs](../src/ELibrary.Data/DataReaderExtensions.cs) citesc coloanele după nume și transformă `NULL` în `null`:

```csharp
public static string? GetNullableString(this OracleDataReader reader, string column)
{
    int i = reader.GetOrdinal(column);
    return reader.IsDBNull(i) ? null : reader.GetString(i);
}

public static int? GetNullableInt(this OracleDataReader reader, string column)
{
    int i = reader.GetOrdinal(column);
    return reader.IsDBNull(i) ? null : Convert.ToInt32(reader.GetDecimal(i));
}
```

Cu ele, maparea unui exemplar se citește ușor. Starea vine din baza de date ca text și devine enumerare (Lucrarea 2), iar coloana `imprumutat` este calculată în SQL:

```csharp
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
```

### Rezultat

Exemplarele cărții *Ion* (`GetCopies(1)`):

| InventoryCode | State | Shelf | Price | IsOnLoan | IsAvailable |
|----|----|----|----|----|----|
| BIB-0001 | Good | R1 | 79,70 | true | false |
| BIB-0002 | Good | R1 | 83,20 | false | true |
| BIB-0003 | Discarded | R1 | 86,70 | false | false |
| BIB-0004 | Worn | R1 | 90,20 | false | true |

Vederea `v_catalog` arată pentru *Ion* 3 exemplare (cel casat nu se numără) și 2 disponibile, la fel ca proprietatea `IsAvailable`.

## 4.7 Domeniile, ca arbore

### Teorie

Tabela `domenii` este o ierarhie: fiecare domeniu are un părinte (`pk_domeniu_parinte`). Interogarea ierarhică din Oracle (`START WITH`, `CONNECT BY`) parcurge arborele în adâncime și dă fiecărei linii nivelul ei (`LEVEL`). `ORDER SIBLINGS BY` ordonează frații între ei, fără să strice ordinea arborelui.

### În proiect

`GetDomains()` citește arborele, iar modelul `Domain` ([src/ELibrary.Core/Models/Domain.cs](../src/ELibrary.Core/Models/Domain.cs)) își calculează textul afișat, indentat după nivel:

```sql
SELECT pk_domeniu, denumire, LEVEL AS nivel, pk_domeniu_parinte
FROM   domenii
START  WITH pk_domeniu_parinte IS NULL
CONNECT BY PRIOR pk_domeniu = pk_domeniu_parinte
ORDER  SIBLINGS BY NLSSORT(denumire, 'NLS_SORT=ROMANIAN')
```

```csharp
public record Domain(int Id, string Name, int Level, int? ParentId)
{
    /// <summary>Numele indentat dupa nivel, pentru liste: "    Roman".</summary>
    public string DisplayName => new string(' ', 4 * (Level - 1)) + Name;

    public override string ToString() => DisplayName;
}
```

### Rezultat

`DisplayName` pentru cele 13 domenii, în ordinea întoarsă de depozit:

```text
Literatură
    Poezie
    Polițist
    Roman
    Științifico-fantastic
Științe
    Fizică
    Matematică
Tehnică
    Informatică
        Baze de date
        Programare
    Inginerie electrică
```

În Lucrarea 5, lista va popula filtrul de domenii al catalogului.

## 4.8 Testele depozitului

### Teorie

Testele de integrare ale unui depozit verifică interogarea pe date cunoscute: baza de test este creată din `sql/` la fiecare rulare, deci rezultatul este mereu același. Fiecare test verifică un singur comportament (un filtru, maparea, ordinea), ca un eșec să arate precis ce s-a stricat.

### În proiect

Câteva teste din [tests/ELibrary.Tests/Data/CatalogRepositoryTests.cs](../tests/ELibrary.Tests/Data/CatalogRepositoryTests.cs):

```csharp
[DbTheory]
[InlineData("morometii")]
[InlineData("MOROMEȚII")]
[InlineData("  romet ")]
public void Search_IgnoresDiacriticsCaseAndSpaces(string text)
{
    Assert.Equal(["Moromeții"], Titles(_catalog.Search(text)));
}

[DbTheory]
[InlineData(1, 18)]    // Literatura, cu romanele, poezia, SF-ul si romanele politiste
[InlineData(10, 7)]    // Informatica: Baze de date + Programare
[InlineData(12, 4)]    // Baze de date
public void Search_ByDomain_IncludesTheSubdomains(int domainId, int expected)
{
    Assert.Equal(expected, _catalog.Search(null, domainId).Count);
}
```

### Rezultat

```text
Test run summary: Passed!
  total: 87
  failed: 0
  succeeded: 87
  skipped: 0
```

## 4.9 Capcane frecvente

> [!WARNING]
> **Atenție**
>
> - **Concatenarea valorilor în SQL**, chiar și „doar pentru un număr”: obiceiul ajunge și la texte. Folosiți mereu parametri.
> - **`BindByName` uitat**: parametrii se leagă după poziție (secțiunea 4.4).
> - **`GetString` pe o coloană `NULL`**: `InvalidCastException`. Folosiți `IsDBNull` sau metodele `GetNullable...`.
> - **`;` la sfârșitul comenzii**: `ORA-00933: SQL command not properly ended`. Caracterul `;` este doar pentru SQL Developer și SQL\*Plus.
> - **Filtrarea în C# a unei liste mari, adusă întreagă din baza de date**: lăsați serverul să filtreze (`WHERE`) și să numere (`COUNT`). Aduceți doar ce afișați.
> - **Ordonarea cu `ORDER BY titlu` simplu**: literele cu diacritice ajung la sfârșit („Câinele” după „Crima”). Folosiți `NLSSORT(..., 'NLS_SORT=ROMANIAN')`.

## 4.10 Testează

1. Rulați testele: `powershell -ExecutionPolicy Bypass -File tests/ruleaza.ps1`.
2. În `CatalogRepositoryTests`, schimbați temporar `"rebreanu"` în `"Rebreanu Liviu"` și explicați de ce testul eșuează. Ce ar trebui schimbat ca să meargă? (Indiciu: `v_catalog.autori` are forma „Liviu Rebreanu”.)
3. Ștergeți temporar `command.BindByName = true;` din `Search` și rulați testele: ce mesaj primiți?

## 4.11 Lucrează singur

Pornind de la `etapa-04`, construiți **fereastra catalogului**: un câmp de căutare, o listă derulantă cu domeniile și un tabel (`DataGridView`) cu rezultatele depozitului. Tabelul se actualizează la fiecare literă scrisă, iar sub el apar exemplarele cărții selectate. Deschideți fereastra din meniul **Catalog** al ferestrei principale. Verificați cu testele din `etapa-05` și comparați fereastra cu capturile din lecția 5.

## 4.12 Verificați-vă înțelegerea

> [!NOTE]
> **Verificați-vă înțelegerea**
>
> 1. De ce este periculoasă comanda `"DELETE FROM cititori WHERE email = '" + email + "'"`?
> 2. Ce rol are condiția `:text IS NULL OR ...`?
> 3. De ce normalizăm textul și în C#, și în SQL?
> 4. De ce depozitul întoarce `IReadOnlyList<CatalogItem>` și nu un `OracleDataReader`?

<details>
<summary>Răspunsuri</summary>

**1.** Utilizatorul poate scrie `' OR '1'='1`: comanda devine `DELETE FROM cititori WHERE email = '' OR '1'='1'` și șterge toți cititorii. Cu un parametru, textul este doar o valoare.

**2.** Face filtrul opțional: când nu se caută nimic (`NULL`), condiția este adevărată pentru toate liniile și se întorc toate cărțile.

**3.** Comparația trebuie făcută între texte transformate la fel: valoarea căutată (în C#) și coloanele (în Oracle, pentru fiecare linie).

**4.** Un `OracleDataReader` ține conexiunea deschisă și obligă apelantul să știe numele coloanelor. Lista de obiecte se poate folosi după închiderea conexiunii, iar fereastra nu depinde de SQL.

</details>

## 4.13 Ce s-a schimbat

```powershell
git diff --stat etapa-03 etapa-04
```

Etapa adaugă:
- în `ELibrary.Core`: modelele `CatalogItem` și `Domain`, normalizarea `SearchText`;
- în `ELibrary.Data`: depozitul `CatalogRepository` și metodele de extensie `DataReaderExtensions`;
- testele `SearchTextTests` și `CatalogRepositoryTests`.

Interfața aplicației nu se schimbă în această lucrare.
