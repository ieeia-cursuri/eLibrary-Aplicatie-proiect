# Lucrarea 11. Programare asincronă: o interfață care nu îngheață

> [!IMPORTANT]
> **Obiectivele lucrării**
>
> - înțelegeți de ce o fereastră „îngheață” când așteaptă baza de date;
> - transformați operațiile cu baza de date în metode asincrone, cu `async` și `await`;
> - anulați o operație care nu mai este necesară, cu `CancellationToken`;
> - evitați greșelile tipice: `async void`, `.Result`, rezultatele sosite prea târziu.

## 11.1 Obiectivul etapei

Până acum, fiecare interogare rula pe firul ferestrei: cât timp aștepta serverul, fereastra nu se redesena și nu răspundea la clicuri. Pe baza de test, interogările durează câteva milisecunde și nu se observă nimic. Pe o rețea lentă sau pe un server încărcat, fereastra îngheață, iar Windows scrie în titlul ei „(Not Responding)”.

În această etapă, catalogul, rapoartele, fereastra principală și fereastra **Despre conexiune** citesc datele **asincron**. Fereastra rămâne utilizabilă cât timp rulează interogarea. O căutare nouă o anulează pe cea veche, iar închiderea ferestrei anulează tot ce era în curs.

## 11.2 Ce trebuie să știi dinainte

> [!NOTE]
> **Înainte de a începe**
>
> Porniți de la `etapa-10`. Recitiți fabrica de conexiuni (Lucrarea 3), depozitul catalogului (Lucrarea 4) și căutarea cu întârziere din fereastra catalogului (secțiunea 5.5).

## 11.3 Firul ferestrei și bucla de mesaje

### Teorie

O aplicație Windows Forms are un **fir al interfeței** (*UI thread*). Pe el rulează **bucla de mesaje**: Windows pune într-o coadă mesaje (o tastă apăsată, un clic, „redesenează-te”, „a trecut intervalul cronometrului”), iar bucla le scoate pe rând și apelează handlerele de evenimente. Toate handlerele noastre (`Click`, `Load`, `Tick`) rulează pe acest fir, unul după altul.

Cât timp un handler rulează, bucla nu scoate alt mesaj din coadă. Dacă handlerul așteaptă 2 secunde răspunsul serverului, fereastra nu se redesenează și nu răspunde 2 secunde. După 5 secunde fără răspuns, Windows o marchează „(Not Responding)” și o desenează estompat.

Regula: **pe firul interfeței nu se așteaptă**. Operațiile lungi (baza de date, rețeaua, fișierele mari) se pornesc, iar firul se întoarce la bucla de mesaje până la sosirea rezultatului.

### În proiect

`MainForm` (`src/ELibrary.App/MainForm.cs`) avea până acum un ocoliș: un apel `Refresh()` înaintea conectării.

```csharp
statusLabel.Text = "Conectare la baza de date...";
Cursor = Cursors.WaitCursor;
Refresh();   // redeseneaza acum, inainte de operatia care blocheaza fereastra
DatabaseInfo info = DatabaseInfo.Read(_database);
```

Fără `Refresh()`, textul „Conectare...” nu apărea niciodată. Mesajul de redesenare stătea în coadă până la sfârșitul handlerului, iar atunci textul era deja „Conectat”. `Refresh()` forța redesenarea, dar fereastra rămânea blocată pe durata conectării. Prima conectare a aplicației (crearea *pool*-ului de conexiuni) poate dura câteva secunde: pe calculatorul de test, 2,4 secunde.

### Rezultat

Am măsurat efectul cu o fereastră de probă. Un `Timer` de 100 ms numără evenimentele `Tick` procesate, cât timp o comandă PL/SQL durează 2 secunde (`DBMS_SESSION.SLEEP(2)`). Comanda rulează sincron, pe firul ferestrei:

```text
sincron:  2081 ms, Tick-uri procesate in timpul comenzii: 1
```

Din cele 20 de `Tick`-uri așteptate, fereastra a procesat unul singur, după terminarea comenzii. Windows nu adună mesajele de cronometru în coadă: păstrează doar unul. La fel s-ar fi întâmplat cu redesenarea, cu clicurile și cu tastele.

## 11.4 async și await

### Teorie

Un **`Task`** reprezintă o operație care se termină cândva și, eventual, produce un rezultat: `Task<IReadOnlyList<CatalogItem>>` este „lista de cărți, când va fi gata”. O metodă **asincronă** pornește operația și întoarce imediat un `Task`, fără să aștepte rezultatul.

Cuvântul **`await`** scrie codul ca și cum ar aștepta, dar nu blochează firul:

```csharp
var books = await _catalog.SearchAsync(text);   // 1. porneste cautarea
summaryLabel.Text = ...;                       // 2. ruleaza cand rezultatul a sosit
```

La `await`, dacă operația nu s-a terminat, metoda se oprește și firul ferestrei se întoarce la bucla de mesaje. Când rezultatul sosește, restul metodei (*continuarea*) este pus în coada ferestrei ca un mesaj obișnuit și rulează **din nou pe firul ferestrei**. De aceea, după `await`, codul poate lucra direct cu controalele. Mecanismul care trimite continuarea înapoi pe firul ferestrei se numește `SynchronizationContext`; Windows Forms îl instalează automat.

O metodă care folosește `await` se marchează cu `async` și întoarce `Task` sau `Task<T>`. Prin convenție, numele ei se termină cu `Async`.

Pentru baza de date, asincronismul nu înseamnă „alt fir care așteaptă”. Cât timp serverul lucrează, niciun fir nu stă blocat. Driverul este anunțat de sistemul de operare când sosesc datele pe rețea.

### În proiect

ODP.NET are variante asincrone pentru toate operațiile: `OpenAsync`, `ExecuteReaderAsync`, `ReadAsync`, `ExecuteScalarAsync`, `ExecuteNonQueryAsync`. `ConnectionFactory.OpenAsync` (`src/ELibrary.Data/ConnectionFactory.cs`):

```csharp
public async Task<OracleConnection> OpenAsync(CancellationToken cancellationToken = default)
{
    var connection = new OracleConnection(ConnectionString);
    try
    {
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        return connection;
    }
    catch
    {
        connection.Dispose();
        throw;
    }
}
```

`CatalogRepository.SearchAsync` (`src/ELibrary.Data/CatalogRepository.cs`) păstrează interogarea din Lucrarea 4. Se schimbă doar deschiderea conexiunii, execuția și citirea liniilor:

```csharp
public async Task<IReadOnlyList<CatalogItem>> SearchAsync(string? text, int? domainId = null,
                                                          CancellationToken cancellationToken = default)
{
    using OracleConnection connection = await database.OpenAsync(cancellationToken).ConfigureAwait(false);
    ...
    using var reader = (OracleDataReader)await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
    while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
    {
        items.Add(new CatalogItem(...));
    }
    return items;
}
```

`ExecuteReaderAsync` este moștenită din clasa de bază `DbCommand` și întoarce un `DbDataReader`. Conversia la `OracleDataReader` ne lasă să folosim în continuare metodele de citire din `DataReaderExtensions`.

**`ConfigureAwait(false)`** spune că acest cod nu are nevoie să revină pe firul ferestrei după `await`. Depozitul nu atinge controale, deci nu are rost să ocupe firul ferestrei. Regula: `ConfigureAwait(false)` în biblioteci (`ELibrary.Data`), niciodată în codul ferestrelor, unde după `await` urmează lucrul cu controalele.

Același tratament l-au primit `GetDomainsAsync`, `GetCopiesAsync`, `ReportRepository.GetMonthlyReportAsync`, `GetYearsAsync` și `DatabaseInfo.ReadAsync`. În fereastra principală, ocolișul cu `Refresh()` dispare:

```csharp
private async void MainForm_Shown(object sender, EventArgs e)
{
    await CheckConnectionAsync();
}

private async Task CheckConnectionAsync()
{
    statusLabel.Text = "Conectare la baza de date...";
    statusLabel.ForeColor = SystemColors.ControlText;
    Cursor = Cursors.AppStarting;
    try
    {
        DatabaseInfo info = await DatabaseInfo.ReadAsync(_database);
        ...
```

`Cursors.AppStarting` este săgeata cu clepsidră: „se lucrează, dar puteți folosi fereastra”. `Cursors.WaitCursor` (doar clepsidra) rămâne pentru operațiile care chiar blochează.

### Rezultat

Aceeași fereastră de probă, cu aceeași comandă de 2 secunde, rulată de data aceasta cu `await cmd.ExecuteNonQueryAsync()`:

```text
asincron: 2083 ms, Tick-uri procesate in timpul comenzii: 19
firul ferestrei inainte de await: 2, dupa await: 2
```

Comanda durează la fel de mult, dar fereastra a procesat 19 `Tick`-uri în timpul ei, deci a rămas vie. Codul de după `await` a rulat pe același fir (numărul 2), firul ferestrei.

Și momentul în care se întoarce apelul, măsurat într-un program de consolă:

```text
   187 ms  thread  2  OpenAsync s-a intors, IsCompleted=False
  2562 ms  thread  8  conexiune deschisa
  2565 ms  thread  8  ExecuteNonQueryAsync (2 s)...
  2636 ms  thread  8  apelul s-a intors, IsCompleted=False
  4658 ms  thread  8  gata
```

`OpenAsync` și `ExecuteNonQueryAsync` se întorc imediat, cu un `Task` neterminat (`IsCompleted=False`). Prima conectare a durat 2,4 secunde. Într-un program de consolă nu există fir al ferestrei, deci continuarea rulează pe un fir din *thread pool* (8), nu pe firul inițial (2). Testul `AsyncTests.ExecuteAsync_ReturnsBeforeTheQueryEnds_AndCanBeCancelled` verifică faptul că apelul se întoarce înainte de sfârșitul interogării.

## 11.5 async void: doar pentru handlerele de evenimente

### Teorie

Un handler de eveniment are semnătura fixă `void Nume(object sender, EventArgs e)`. Pentru a folosi `await` în el, îl declarăm **`async void`**. Este singurul loc în care `async void` este corect.

O metodă `async void` nu întoarce un `Task`, deci apelantul nu poate aștepta terminarea ei și nu poate prinde excepțiile ei. O excepție neprinsă dintr-un `async void` oprește aplicația. De aceea:
- handlerul `async void` este scurt și apelează o metodă `async Task`, care face treaba;
- excepțiile se prind cu `try`/`catch` în metoda `async Task`, unde au sens pentru utilizator.

### În proiect

În `CatalogForm` (`src/ELibrary.App/CatalogForm.cs`), handlerele cronometrului și ale listei de domenii doar așteaptă `LoadBooksAsync`:

```csharp
private async void searchTimer_Tick(object sender, EventArgs e)
{
    searchTimer.Stop();
    await LoadBooksAsync();
}

private async void domainComboBox_SelectionChangeCommitted(object sender, EventArgs e)
{
    await LoadBooksAsync();
}
```

`LoadBooksAsync` prinde erorile bazei de date și le arată, ca înainte, cu `ShowError`. Legătura din `*.Designer.cs` (`searchTimer.Tick += searchTimer_Tick;`) nu se schimbă: un handler `async void` se leagă de eveniment exact ca unul obișnuit.

### Rezultat

Fereastra catalogului arată la fel ca în Lucrarea 5. Diferența se vede doar pe o rețea lentă: în timpul căutării, bara de jos arată „Se caută...”, iar fereastra se poate muta, redimensiona sau închide.

## 11.6 Anularea: ultima cerere câștigă

### Teorie

O operație asincronă poate deveni inutilă înainte să se termine: utilizatorul a scris încă o literă, a ales alt domeniu sau a închis fereastra. Anularea în .NET folosește două obiecte:
- **`CancellationTokenSource`**: cel care anulează (`Cancel()`);
- **`CancellationToken`**: „biletul” primit de operație, prin care află că a fost anulată.

Metodele asincrone primesc token-ul ca ultim parametru. Când este anulat, operația se oprește și aruncă `OperationCanceledException`. ODP.NET trimite atunci serverului o cerere de întrerupere (*break*). Serverul oprește interogarea și răspunde cu eroarea ORA-01013.

Mai e o situație, mai subtilă. Căutarea „reb” pornește, apoi utilizatorul scrie „rebreanu” și pornește a doua căutare. Dacă prima se termină **după** a doua, rezultatul ei vechi suprascrie lista corectă. Anularea primei căutări la pornirea celei de-a doua rezolvă problema. Totuși, rezultatul poate sosi exact în clipa anulării, așa că după `await` mai verificăm o dată token-ul.

### În proiect

`LatestOperation` (`src/ELibrary.Core/LatestOperation.cs`) păstrează sursa operației curente și o anulează la pornirea uneia noi:

```csharp
public CancellationToken Start()
{
    Cancel();
    _current = new CancellationTokenSource();
    return _current.Token;
}
```

`LoadBooksAsync` cere un token nou la fiecare căutare și verifică token-ul după `await`:

```csharp
CancellationToken token = _search.Start();
summaryLabel.Text = "Se caută...";
Cursor = Cursors.AppStarting;   // sageata cu clepsidra: se lucreaza, dar fereastra raspunde
try
{
    IReadOnlyList<CatalogItem> books = await _catalog.SearchAsync(searchTextBox.Text, domainId, token);
    token.ThrowIfCancellationRequested();   // rezultatul a sosit, dar intre timp a pornit alta cautare
    booksBindingSource.DataSource = books;
    summaryLabel.Text = CatalogSummary.Describe(books);
    ...
}
catch (OperationCanceledException)
{
    return;   // cautarea mai noua (sau inchiderea ferestrei) se ocupa de rest
}
```

Exemplarele cărții selectate au propria `LatestOperation`: cu săgețile prin listă, fiecare carte nouă anulează citirea exemplarelor celei de dinainte. La închiderea ferestrei, ambele operații se anulează:

```csharp
private void CatalogForm_FormClosed(object sender, FormClosedEventArgs e)
{
    _search.Dispose();
    _copies.Dispose();
}
```

Fără această anulare, un rezultat sosit după închidere ar încerca să umple o listă care nu mai există (`ObjectDisposedException`). În fereastra rapoartelor, o perioadă nouă anulează citirea celei vechi, iar butonul **Salvează CSV...** este dezactivat cât timp raportul se încarcă.

### Rezultat

Un program de probă a anulat după 500 ms două comenzi lungi:

```text
  5103 ms  sleep: OperationCanceledException (ORA-01013: user requested cancel of current operation)
   600 ms  interogare grea: OperationCanceledException (ORA-01013: user requested cancel of current operation)
```

Interogarea grea (un produs cartezian peste `all_objects`) s-a oprit la 100 ms după anulare. `DBMS_SESSION.SLEEP(5)` nu s-a lăsat întreruptă: serverul a răspuns cu ORA-01013 abia după cele 5 secunde. Anularea este o **cerere**, iar serverul o onorează când poate. Pentru a demonstra anularea, testul `AsyncTests` folosește deci interogarea grea, nu `SLEEP`. După anulare, conexiunea rămâne utilizabilă: testul rulează pe ea `SELECT COUNT(*) FROM carti` și primește 29.

Testele `LatestOperationTests` verifică regula „ultima cerere câștigă” fără baza de date: o așteptare de 30 de secunde (`Task.Delay`) se oprește imediat ce pornește operația următoare.

## 11.7 Ce rămâne sincron

Am făcut asincrone ferestrele în care utilizatorul caută sau răsfoiește: catalogul, rapoartele, fereastra principală, fereastra conexiunii. Formularele de editare (cititor, carte nouă, împrumut) sunt modale: utilizatorul așteaptă oricum rezultatul salvării, iar fereastra nu poate fi folosită între timp. Lista cititorilor și lista împrumuturilor citesc puține linii și rămân sincrone. Transformarea lor după același model este un exercițiu bun (secțiunea 11.9).

## 11.8 Capcane frecvente

> [!WARNING]
> **Atenție**
>
> - **`.Result` sau `.Wait()` pe un `Task`, pe firul ferestrei**: firul așteaptă blocat, deci fereastra îngheață, ca la apelul sincron. Dacă metoda așteptată are nevoie să revină pe firul ferestrei (un `await` fără `ConfigureAwait(false)`), aplicația se blochează definitiv (*deadlock*): fiecare așteaptă după celălalt.
> - **`async void` în afara handlerelor**: excepțiile nu mai pot fi prinse de apelant, iar terminarea nu poate fi așteptată.
> - **Rezultatul vechi peste cel nou**: fără anularea operației anterioare și fără verificarea token-ului după `await`, o căutare lentă suprascrie rezultatul uneia mai noi.
> - **Controale atinse după `ConfigureAwait(false)`**: continuarea rulează pe alt fir, iar Windows Forms aruncă `InvalidOperationException` (*cross-thread operation*). `ConfigureAwait(false)` se folosește doar în biblioteci.
> - **`Task.Run` în jurul unui apel sincron la baza de date**: fereastra nu mai îngheață, dar un fir stă blocat pe durata interogării. Este o soluție doar pentru bibliotecile fără metode asincrone.
> - **Încrederea că anularea este imediată**: serverul o onorează când poate (vezi `DBMS_SESSION.SLEEP`).

## 11.9 Testează

1. Rulați testele: `powershell -ExecutionPolicy Bypass -File tests/ruleaza.ps1` (195 de teste).
2. Opriți baza de date de lucru (`docker compose stop`) și porniți aplicația. Cât timp conectarea eșuează, mutați fereastra principală și deschideți meniurile: fereastra răspunde. Porniți apoi baza (`docker compose start`) și folosiți **Ajutor → Despre conexiune... → Testează din nou**.
3. În catalog, scrieți repede un text, ștergeți-l și scrieți altul. Lista arată întotdeauna rezultatul ultimului text.
4. Puneți un punct de întrerupere (*breakpoint*) după `await _catalog.SearchAsync(...)` și urmăriți în fereastra **Threads** din Visual Studio pe ce fir rulează codul.

## 11.10 Lucrează singur

Pornind de la `etapa-11`, adăugați autentificarea: o tabelă de utilizatori (nume, rol și parola păstrată doar ca *hash* cu „sare”), o fereastră de autentificare afișată înaintea ferestrei principale și meniuri disponibile după rol. De exemplu, doar administratorul adaugă cărți și vede rapoartele. Verificați cu testele din `etapa-12`.

## 11.11 Verificați-vă înțelegerea

> [!NOTE]
> **Verificați-vă înțelegerea**
>
> 1. De ce textul „Conectare la baza de date...” nu apărea fără `Refresh()` în varianta sincronă?
> 2. Pe ce fir rulează codul de după `await` într-un handler al ferestrei? Dar în `CatalogRepository`?
> 3. De ce verificăm token-ul și după ce `SearchAsync` s-a terminat cu succes?
> 4. De ce `LoadBooksAsync` întoarce `Task`, iar `searchTimer_Tick` întoarce `void`?
> 5. Ce s-ar întâmpla dacă `CatalogForm_FormClosed` nu ar anula operațiile în curs?

<details>
<summary>Răspunsuri</summary>

**1.** Schimbarea textului doar pune în coadă un mesaj de redesenare. Bucla de mesaje îl procesa abia după terminarea handlerului, când textul era deja altul.

**2.** În fereastră, pe firul ferestrei, datorită `SynchronizationContext`. În `CatalogRepository`, cu `ConfigureAwait(false)`, pe un fir din *thread pool*.

**3.** Rezultatul poate sosi exact când pornește o căutare nouă. Interogarea s-a terminat deja, deci nu mai are ce anula, dar rezultatul ei este vechi și nu trebuie afișat.

**4.** Handlerul trebuie să aibă semnătura impusă de eveniment (`void`). `LoadBooksAsync` întoarce `Task`, ca apelanții să o poată aștepta (de exemplu `newBookButton_Click`, care selectează cartea nouă după reîncărcare).

**5.** Un rezultat sosit după închidere ar încerca să lucreze cu controale deja eliberate, iar interogarea ar continua inutil pe server.

</details>

## 11.12 Ce s-a schimbat

```powershell
git diff --stat etapa-10 etapa-11
```

Etapa adaugă:
- în `ELibrary.Core`: `LatestOperation` („ultima cerere câștigă”);
- în `ELibrary.Data`: `ConnectionFactory.OpenAsync`; metodele asincrone `SearchAsync`, `GetDomainsAsync`, `GetCopiesAsync`, `GetMonthlyReportAsync`, `GetYearsAsync`, `DatabaseInfo.ReadAsync`, care înlocuiesc variantele sincrone;
- în `ELibrary.App`: încărcarea asincronă în `CatalogForm`, `ReportsForm`, `MainForm`, `ConnectionInfoForm` și `BookEditForm`;
- testele `LatestOperationTests` și `AsyncTests`; testele depozitelor folosesc metodele asincrone.
