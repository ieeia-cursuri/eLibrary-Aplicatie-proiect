# Lucrarea 3. Conectarea la Oracle cu ODP.NET și fișierul de configurare

> [!IMPORTANT]
> **Obiectivele lucrării**
>
> - adăugați stratul de acces la date, `ELibrary.Data`, cu driverul ODP.NET;
> - păstrați șirul de conexiune într-un fișier de configurare, nu în cod;
> - deschideți și închideți corect o conexiune; înțelegeți rolul pool-ului de conexiuni;
> - executați prima interogare și citiți rezultatul cu un `OracleDataReader`;
> - transformați erorile de conexiune în mesaje clare și scrieți primele teste de integrare.

## 3.1 Obiectivul etapei

Aplicația se conectează la baza de date. La pornire, bara de stare arată contul conectat, versiunea serverului și numărul de cărți din catalog, iar **Ajutor → Despre conexiune** deschide o fereastră cu detaliile conexiunii. Dacă serverul nu răspunde, utilizatorul vede un mesaj clar, nu o excepție.

## 3.2 Ce trebuie să știi dinainte

> [!NOTE]
> **Înainte de a începe**
>
> Porniți de la `etapa-02` și porniți baza de lucru: `docker compose up -d` (Lucrarea 0, secțiunea 0.5). Containerul `elib-app-db` trebuie să fie în starea `(healthy)`.

Din eLibrary DB folosim contul `bib_6403_1` și serviciul `XEPDB1` (Lucrarea 1 din acel proiect). Din Lucrarea 2 folosim referințele între proiecte.

## 3.3 ADO.NET și ODP.NET

### Teorie

**ADO.NET** este partea din .NET care lucrează cu baze de date relaționale. Definește câteva clase abstracte, aceleași pentru orice server:

| Clasa ADO.NET | Ce reprezintă | Pentru Oracle |
|----|----|----|
| `DbConnection` | conexiunea la server | `OracleConnection` |
| `DbCommand` | o comandă SQL sau un apel de procedură | `OracleCommand` |
| `DbParameter` | un parametru al comenzii (Lucrarea 4) | `OracleParameter` |
| `DbDataReader` | rezultatul unui `SELECT`, citit linie cu linie | `OracleDataReader` |
| `DbTransaction` | o tranzacție (Lucrarea 8) | `OracleTransaction` |

Fiecare server are un **furnizor** (*data provider*) care implementează aceste clase. Pentru Oracle, furnizorul oficial este **ODP.NET** (*Oracle Data Provider for .NET*). Varianta **managed**, pachetul NuGet `Oracle.ManagedDataAccess.Core`, este scrisă integral în C#: nu cere instalarea unui client Oracle și rulează pe Windows, Linux și macOS.

### În proiect

Stratul de acces la date este un proiect nou, `src/ELibrary.Data`, o bibliotecă `net10.0` cu referință la `ELibrary.Core`. [src/ELibrary.Data/ELibrary.Data.csproj](../src/ELibrary.Data/ELibrary.Data.csproj):

```xml
<ItemGroup>
  <!-- ODP.NET, driverul Oracle pentru .NET, scris integral in C# (nu cere Oracle Client) -->
  <PackageReference Include="Oracle.ManagedDataAccess.Core" Version="23.26.401" />
  <!-- citirea configurarii din appsettings.json si din variabilele de mediu -->
  <PackageReference Include="Microsoft.Extensions.Configuration.Json" Version="10.0.16" />
  <PackageReference Include="Microsoft.Extensions.Configuration.EnvironmentVariables" Version="10.0.16" />
</ItemGroup>
```

Comenzile cu care am creat proiectul și legăturile lui:

```powershell
dotnet new classlib -n ELibrary.Data -o src/ELibrary.Data
dotnet add src/ELibrary.Data package Oracle.ManagedDataAccess.Core --version 23.26.401
dotnet sln ELibrary.slnx add src/ELibrary.Data/ELibrary.Data.csproj
dotnet add src/ELibrary.Data reference src/ELibrary.Core
dotnet add src/ELibrary.App reference src/ELibrary.Data
dotnet add tests/ELibrary.Tests reference src/ELibrary.Data
```

> [!NOTE]
> **Dependențe noi**
>
> - **Oracle.ManagedDataAccess.Core** (Oracle, licență gratuită): driverul ODP.NET;
> - **Microsoft.Extensions.Configuration.Json** și **.EnvironmentVariables** (Microsoft, MIT): citirea configurării din fișiere JSON și din variabilele de mediu, ca în aplicațiile ASP.NET.

### Rezultat

Soluția are acum patru proiecte, ca în Figura 0.1: `ELibrary.App` → `ELibrary.Data` → `ELibrary.Core`, iar testele folosesc `Core` și `Data`.

## 3.4 Șirul de conexiune și configurarea

### Teorie

Un **șir de conexiune** (*connection string*) spune driverului unde este serverul și cu ce cont ne conectăm. Pentru ODP.NET:

```text
User Id=bib_6403_1;Password=Bib6403_1;Data Source=localhost:1523/XEPDB1
```

`Data Source` folosește forma **Easy Connect**, `gazda:port/serviciu`. Șirul nu se scrie în cod: se schimbă de la un calculator la altul (alt port, alt server, altă parolă). Îl păstrăm într-un **fișier de configurare**, `appsettings.json`, citit la pornire.

Biblioteca `Microsoft.Extensions.Configuration` combină mai multe **surse de configurare**. O sursă adăugată mai târziu o suprascrie pe cea de dinainte, deci fiecare calculator poate schimba doar ce îi trebuie:

1. `appsettings.json` – valorile implicite, în repository;
2. `appsettings.Local.json` – opțional, doar pe calculatorul vostru (în `.gitignore`);
3. **variabilele de mediu** cu prefixul `ELIB_`, de exemplu `ELIB_ConnectionStrings__Biblioteca` (`__` separă secțiunile). Le folosesc testele și livrarea aplicației.

### În proiect

[src/ELibrary.App/appsettings.json](../src/ELibrary.App/appsettings.json) are șirul pentru baza de lucru (portul 1523):

```json
{
  "ConnectionStrings": {
    "Biblioteca": "User Id=bib_6403_1;Password=Bib6403_1;Data Source=localhost:1523/XEPDB1"
  }
}
```

Fișierul trebuie copiat lângă `ELibrary.App.exe`, de unde îl citește aplicația. În [src/ELibrary.App/ELibrary.App.csproj](../src/ELibrary.App/ELibrary.App.csproj):

```xml
<ItemGroup>
  <!-- configurarea se copiaza langa ELibrary.App.exe, de unde o citeste aplicatia -->
  <None Update="appsettings.json" CopyToOutputDirectory="PreserveNewest" />
  <None Update="appsettings.Local.json" CopyToOutputDirectory="PreserveNewest" Condition="Exists('appsettings.Local.json')" />
</ItemGroup>
```

Citirea, în [src/ELibrary.Data/DatabaseConfig.cs](../src/ELibrary.Data/DatabaseConfig.cs):

```csharp
public static IConfiguration Load(string? baseDirectory = null, bool includeEnvironment = true)
{
    var builder = new ConfigurationBuilder()
        .SetBasePath(baseDirectory ?? AppContext.BaseDirectory)
        .AddJsonFile("appsettings.json", optional: true)
        .AddJsonFile("appsettings.Local.json", optional: true);
    if (includeEnvironment)
    {
        builder.AddEnvironmentVariables("ELIB_");
    }
    return builder.Build();
}
```

`AppContext.BaseDirectory` este folderul programului (`bin/Debug/net10.0-windows/`). La pornire, [src/ELibrary.App/Program.cs](../src/ELibrary.App/Program.cs) încarcă configurarea, creează fabrica de conexiuni și o dă ferestrei principale:

```csharp
IConfiguration configuration = DatabaseConfig.Load();
ConnectionFactory database;
try
{
    database = ConnectionFactory.FromConfiguration(configuration);
}
catch (InvalidOperationException ex)
{
    MessageBox.Show(ex.Message, "eLibrary", MessageBoxButtons.OK, MessageBoxIcon.Error);
    return;
}

Application.Run(new MainForm(database));
```

### Rezultat

Vreți să folosiți baza din proiectul eLibrary DB (portul 1522)? Nu modificați `appsettings.json`. Creați `src/ELibrary.App/appsettings.Local.json`, care rămâne doar pe calculatorul vostru:

```json
{
  "ConnectionStrings": {
    "Biblioteca": "User Id=bib_6403_1;Password=Bib6403_1;Data Source=localhost:1522/XEPDB1"
  }
}
```

Testul `Load_LocalFileOverridesAppSettings` verifică această prioritate.

## 3.5 Conexiunea și pool-ul de conexiuni

### Teorie

Deschiderea unei conexiuni fizice este scumpă: rețea, autentificare, crearea unei sesiuni pe server. De aceea ODP.NET păstrează conexiunile închise într-un **pool** (o rezervă) și le refolosește: `Close()` sau `Dispose()` nu închide conexiunea fizică, ci o pune înapoi în pool, iar următorul `Open()` o ia de acolo.

Regula care decurge de aici: **deschideți conexiunea cât mai târziu și închideți-o cât mai repede**, câte una pentru fiecare operație. Instrucțiunea **`using`** garantează închiderea, chiar dacă apare o excepție: la ieșirea din bloc se apelează automat `Dispose()`.

### În proiect

[src/ELibrary.Data/ConnectionFactory.cs](../src/ELibrary.Data/ConnectionFactory.cs) creează conexiuni deschise:

```csharp
/// <summary>O conexiune noua, deja deschisa. Apelantul o inchide (using).</summary>
public OracleConnection Open()
{
    var connection = new OracleConnection(ConnectionString);
    try
    {
        connection.Open();
        return connection;
    }
    catch
    {
        connection.Dispose();
        throw;
    }
}

/// <summary>Sirul de conexiune cu parola ascunsa, pentru afisare.</summary>
public string SafeDescription()
{
    var builder = new OracleConnectionStringBuilder(ConnectionString);
    if (!string.IsNullOrEmpty(builder.Password)) builder.Password = "*****";
    return builder.ConnectionString;
}
```

Dacă `Open()` eșuează, obiectul conexiunii se eliberează înainte ca excepția să plece mai departe (`throw;` o aruncă din nou, neschimbată). `OracleConnectionStringBuilder` desparte șirul în proprietăți, așa că putem ascunde parola înainte de afișare. Cine folosește fabrica scrie:

```csharp
using OracleConnection connection = factory.Open();
// ... comenzi ...
// la sfarsitul blocului: connection.Dispose(), deci conexiunea se intoarce in pool
```

### Rezultat

Am deschis patru conexiuni la rând, din același program, cu și fără pool (`Pooling=false` în șirul de conexiune):

| Conexiunea | Cu pool (implicit) | Fără pool |
|----|----|----|
| 1 | 2516,9 ms | 2554,5 ms |
| 2 | 4,3 ms | 50,9 ms |
| 3 | 0,1 ms | 52,7 ms |
| 4 | 0,1 ms | 54,5 ms |

Prima conexiune durează aproximativ 2,5 secunde: driverul se inițializează, iar serverul creează sesiunea. Fără pool, fiecare conexiune nouă costă aproximativ 50 ms. Cu pool, următoarele conexiuni sunt aproape instantanee.

## 3.6 Prima interogare

### Teorie

O comandă SQL se execută în trei pași:

1. **comanda**: `connection.CreateCommand()`, apoi textul SQL în `CommandText`. Spre deosebire de SQL Developer, textul nu se termină cu `;`;
2. **execuția**: metoda depinde de rezultatul așteptat:
   - `ExecuteReader()` pentru un `SELECT` cu mai multe linii;
   - `ExecuteScalar()` pentru o singură valoare;
   - `ExecuteNonQuery()` pentru `INSERT`/`UPDATE`/`DELETE` (întoarce numărul de linii modificate);
3. **citirea**: `reader.Read()` trece la linia următoare și întoarce `false` la sfârșit; `GetString(i)`, `GetInt32(i)`... citesc coloana cu numărul `i` (de la 0).

### În proiect

[src/ELibrary.Data/DatabaseInfo.cs](../src/ELibrary.Data/DatabaseInfo.cs) citește informațiile despre conexiune:

```csharp
public static DatabaseInfo Read(ConnectionFactory factory)
{
    var watch = Stopwatch.StartNew();
    using OracleConnection connection = factory.Open();
    watch.Stop();

    using OracleCommand command = connection.CreateCommand();
    command.CommandText =
        "SELECT USER, SYS_CONTEXT('USERENV', 'SERVICE_NAME'), SYS_CONTEXT('USERENV', 'SERVER_HOST'), " +
        "       (SELECT COUNT(*) FROM carti) " +
        "FROM   dual";
    using OracleDataReader reader = command.ExecuteReader();
    reader.Read();
    return new DatabaseInfo(
        ServerVersion: connection.ServerVersion,
        User: reader.GetString(0),
        Service: reader.GetString(1),
        Host: reader.GetString(2),
        BookCount: reader.GetInt32(3),
        ConnectTime: watch.Elapsed);
}
```

`SYS_CONTEXT('USERENV', ...)` este o funcție Oracle care spune ce știe serverul despre sesiunea curentă. Rezultatul este un `record` (Lucrarea 2) cu șase proprietăți. Fereastra principală îl afișează în bara de stare, după ce fereastra a apărut pe ecran (evenimentul `Shown`), în [src/ELibrary.App/MainForm.cs](../src/ELibrary.App/MainForm.cs):

```csharp
private void CheckConnection()
{
    statusLabel.Text = "Conectare la baza de date...";
    statusLabel.ForeColor = SystemColors.ControlText;
    Cursor = Cursors.WaitCursor;
    Refresh();   // redeseneaza acum, inainte de operatia care blocheaza fereastra
    try
    {
        DatabaseInfo info = DatabaseInfo.Read(_database);
        statusLabel.Text = $"Conectat: {info.User}@{info.Service} · Oracle {info.ServerVersion} · {info.BookCount} cărți în catalog";
    }
    catch (Exception ex)
    {
        statusLabel.Text = "Neconectat: " + DatabaseErrors.Describe(ex);
        statusLabel.ForeColor = Color.Firebrick;
    }
    finally
    {
        Cursor = Cursors.Default;
    }
}
```

Fereastra nouă [ConnectionInfoForm](../src/ELibrary.App/ConnectionInfoForm.cs) afișează aceleași informații într-un `ListView` cu două coloane (proprietatea `View = View.Details`), iar butonul **Testează din nou** le citește iar.

### Rezultat

![Bara de stare după conectare](img/03-fereastra-principala.png)

*Figura 3.1: Fereastra principală, conectată la baza de test*

![Fereastra Despre conexiune](img/03-despre-conexiune.png)

*Figura 3.2: Ajutor → Despre conexiune: parola este ascunsă, iar prima conectare a durat 2,5 secunde*

Capturile din lecții sunt făcute pe baza de test (portul 1524), deci gazda serverului este identificatorul containerului `elib-app-test`. Cât timp aplicația se conectează, fereastra nu răspunde: în Lucrarea 11 vom muta operațiile lungi în fundal.

## 3.7 Erorile de conexiune

### Teorie

Când serverul refuză sau nu răspunde, ODP.NET aruncă o **`OracleException`**. Proprietatea `Number` conține numărul erorii Oracle (`1017` pentru `ORA-01017`). La conectare, ODP.NET 23 raportează o eroare generală, `ORA-50201: Failed to connect to server`, iar cauza exactă este într-o **excepție interioară** (`InnerException`), de exemplu:

- `ORA-12541: Cannot connect. No listener at host ::1 port 1599` – pe acel port nu ascultă niciun server;
- `ORA-12514: Cannot connect to database. Service XEPDB9 is not registered with the listener` – serviciul nu există.

Utilizatorul nu trebuie să vadă textul excepției, ci o explicație și un pas de urmat.

### În proiect

[src/ELibrary.Data/DatabaseErrors.cs](../src/ELibrary.Data/DatabaseErrors.cs) caută codul cel mai precis, coborând prin excepțiile interioare, apoi alege mesajul:

```csharp
public static int? OracleCode(Exception ex)
{
    int? code = null;
    for (Exception? e = ex; e != null; e = e.InnerException)
    {
        if (e is OracleException { Number: > 0 } oracle) code = oracle.Number;
        Match m = OraCode().Match(e.Message);
        if (m.Success) code = int.Parse(m.Groups[1].Value);
    }
    return code;
}

public static string Describe(Exception ex)
{
    int? code = OracleCode(ex);
    return code switch
    {
        1017 => "Utilizatorul sau parola sunt greșite (ORA-01017). Verificați șirul de conexiune din appsettings.json.",
        12514 => "Serverul nu cunoaște serviciul cerut (ORA-12514). Verificați numele serviciului (XEPDB1).",
        12541 or 12543 or 12545 or 50201 =>
            $"Serverul nu răspunde (ORA-{code}). Porniți baza (docker compose up -d) și verificați portul.",
        int c => $"Eroare Oracle ORA-{c:00000}: {Innermost(ex).Message.Split('\n')[0]}",
        null => ex.Message
    };
}
```

`e is OracleException { Number: > 0 } oracle` este un **tipar de proprietate**: verifică tipul și o proprietate deodată și, dacă se potrivește, dă variabila `oracle`.

### Rezultat

Aceeași fereastră, cu un șir de conexiune care indică portul 1599, pe care nu ascultă niciun server:

![Fereastra Despre conexiune, fără server](img/03-conexiune-esuata.png)

*Figura 3.3: Eroarea de conexiune, explicată pentru utilizator*

## 3.8 Teste de integrare

### Teorie

Un **test de integrare** verifică lucrul cu o componentă reală: aici, baza de date Oracle. Este mai lent decât un test unitar și are nevoie de un server pornit, cu date cunoscute. Folosim baza de test (Lucrarea 0, secțiunea 0.8), creată din nou la fiecare rulare a scriptului `tests/ruleaza.ps1`. Scriptul îi dă testelor șirul de conexiune prin variabila de mediu `ELIB_ConnectionStrings__Biblioteca`.

### În proiect

Testele care au nevoie de Oracle folosesc atributul nostru `[DbFact]`, în loc de `[Fact]`. Dacă variabila de mediu lipsește (de exemplu, când rulați `dotnet test` fără script), aceste teste sunt **sărite** (*skipped*), cu un motiv, în loc să eșueze. Din [tests/ELibrary.Tests/TestDatabase.cs](../tests/ELibrary.Tests/TestDatabase.cs):

```csharp
/// <summary>Un test care are nevoie de Oracle: este sarit daca baza de test lipseste.</summary>
public sealed class DbFactAttribute : FactAttribute
{
    public DbFactAttribute([CallerFilePath] string? sourceFilePath = null, [CallerLineNumber] int sourceLineNumber = -1)
        : base(sourceFilePath, sourceLineNumber)
    {
        if (!TestDatabase.IsConfigured) Skip = TestDatabase.SkipReason;
    }
}

[CollectionDefinition("Baza", DisableParallelization = true)]
public class DatabaseCollection;
```

xUnit rulează implicit clasele de teste **în paralel**. Testele cu baza de date vor modifica date în lucrările următoare, deci le punem în colecția `"Baza"`, care rulează secvențial. Primele teste de integrare, în [tests/ELibrary.Tests/Data/ConnectionTests.cs](../tests/ELibrary.Tests/Data/ConnectionTests.cs):

```csharp
[Collection("Baza")]
public class ConnectionTests
{
    [DbFact]
    public void DatabaseInfo_ReadsUserServiceAndBookCount()
    {
        DatabaseInfo info = DatabaseInfo.Read(TestDatabase.Factory);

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
```

Testele unitare noi verifică ordinea surselor de configurare ([DatabaseConfigTests.cs](../tests/ELibrary.Tests/Data/DatabaseConfigTests.cs)) și traducerea erorilor ([DatabaseErrorsTests.cs](../tests/ELibrary.Tests/Data/DatabaseErrorsTests.cs)). Acestea din urmă construiesc o excepție cu aceeași formă ca a ODP.NET, fără server.

### Rezultat

Fără baza de test, cele trei teste de integrare sunt sărite:

```text
Test run summary: Passed!
  total: 62
  failed: 0
  succeeded: 59
  skipped: 3
```

Cu scriptul `tests/ruleaza.ps1`, care pornește baza de test, toate rulează:

```text
Test run summary: Passed!
  total: 62
  failed: 0
  succeeded: 62
  skipped: 0
  duration: 6s 261ms
```

## 3.9 Capcane frecvente

> [!WARNING]
> **Atenție**
>
> - **Conexiunea uitată deschisă** (fără `using`): pool-ul se golește, iar după câteva zeci de operații aplicația așteaptă o conexiune liberă și se oprește cu o eroare de timeout.
> - **O singură conexiune deschisă pe toată durata aplicației**: se pierde la orice întrerupere a rețelei și ține ocupată o sesiune pe server. Folosiți câte o conexiune pe operație: pool-ul face asta ieftin.
> - **Șirul de conexiune scris în cod** sau parola voastră reală pusă în `appsettings.json` din Git. Folosiți `appsettings.Local.json` (exclus din Git) sau variabile de mediu.
> - **`appsettings.json` necopiat lângă program** (lipsește `CopyToOutputDirectory`): aplicația spune că lipsește șirul de conexiune.
> - **Mesajul excepției afișat direct utilizatorului**: `ORA-50201: Oracle Communication...` nu-i spune ce să facă.

## 3.10 Testează

1. Porniți aplicația cu baza de lucru pornită: bara de stare arată conexiunea. Deschideți **Ajutor → Despre conexiune** și apăsați de câteva ori **Testează din nou**: timpul de conectare scade sub o milisecundă.
2. Opriți baza (`docker compose stop`), apăsați din nou **Testează din nou**, apoi reporniți baza (`docker compose start`).
3. Creați un `appsettings.Local.json` cu alt port și verificați că aplicația îl folosește.
4. Testele: `powershell -ExecutionPolicy Bypass -File tests/ruleaza.ps1`. Doar cele unitare: `dotnet test --solution ELibrary.slnx`.

## 3.11 Lucrează singur

Pornind de la `etapa-03`, scrieți în `ELibrary.Data` un **depozit** (*repository*) pentru catalog: o clasă `CatalogRepository` cu metoda `Search(text, domainId)`, care întoarce cărțile din vederea `v_catalog` al căror titlu sau autor conține textul dat, opțional dintr-un domeniu, și o metodă care întoarce lista domeniilor. Textul căutat se transmite ca **parametru** al comenzii, nu lipit în textul SQL. Verificați cu testele din `etapa-04`.

## 3.12 Verificați-vă înțelegerea

> [!NOTE]
> **Verificați-vă înțelegerea**
>
> 1. De ce driverul ODP.NET *managed* este potrivit pentru proiectul nostru?
> 2. Ce se întâmplă când apelați `Dispose()` pe o conexiune deschisă, cu pool-ul activ?
> 3. În ce ordine sunt citite sursele de configurare? Care câștigă?
> 4. De ce testele de integrare sunt sărite, nu eșuate, când lipsește baza de test?

<details>
<summary>Răspunsuri</summary>

**1.** Este un singur pachet NuGet, scris în C#: nu cere instalarea unui client Oracle și rulează pe orice sistem, inclusiv pe serverele Linux care rulează testele.

**2.** Conexiunea fizică nu se închide: se întoarce în pool și va fi refolosită de următorul `Open()` cu același șir de conexiune.

**3.** `appsettings.json`, apoi `appsettings.Local.json`, apoi variabilele de mediu `ELIB_...`. Câștigă ultima sursă care definește valoarea.

**4.** Ca `dotnet test` să poată rula oricând testele unitare, fără server. Un test sărit spune clar ce lipsește. Scriptul complet (`ruleaza.ps1`, GitHub Actions) pornește baza și rulează toate testele.

</details>

## 3.13 Ce s-a schimbat

```powershell
git diff --stat etapa-02 etapa-03
```

Etapa adaugă:
- proiectul `src/ELibrary.Data`, cu clasele `DatabaseConfig`, `ConnectionFactory`, `DatabaseInfo` și `DatabaseErrors`;
- în aplicație: `appsettings.json`, fereastra `ConnectionInfoForm` și starea conexiunii în bara de stare. `MainForm` primește fabrica de conexiuni în constructor;
- testele `tests/ELibrary.Tests/Data/` și atributele `[DbFact]`/`[DbTheory]`.

Scriptul `tests/ruleaza.ps1` dă testelor șirul de conexiune al bazei de test.
