# Lucrarea 13. Livrarea aplicației: jurnal, erori, publicare

> [!IMPORTANT]
> **Obiectivele lucrării**
>
> - scrieți un jurnal (*log*) al aplicației: erorile și operațiile importante, într-un fișier pe zi;
> - prindeți excepțiile pe care nu le-a tratat nicio fereastră, fără ca aplicația să se închidă brusc;
> - dați aplicației o versiune;
> - publicați aplicația ca un singur fișier executabil, care merge fără .NET instalat.

## 13.1 Obiectivul etapei

Aplicația face tot ce îi cere biblioteca. Rămâne de pregătit pentru calculatoarele bibliotecii, unde nu există Visual Studio și nici un programator care să citească mesajele din consolă. Când ceva nu merge, bibliotecara trebuie să vadă un mesaj pe înțelesul ei, iar cine repară aplicația trebuie să găsească tot ce s-a întâmplat într-un fișier.

Etapa adaugă jurnalul, plasa de siguranță pentru erorile neprevăzute, versiunea 1.0.0 și publicarea cu `dotnet publish`.

## 13.2 Ce trebuie să știi dinainte

> [!NOTE]
> **Înainte de a începe**
>
> Porniți de la `etapa-12`. Recitiți traducerea erorilor Oracle în mesaje (`DatabaseErrors`, Lucrarea 7), excepțiile din metodele `async void` (Lucrarea 11) și fișierul de configurare (Lucrarea 3).

## 13.3 Jurnalul aplicației

### Teorie

Un **jurnal** (*log*) este un fișier text în care aplicația scrie, pe câte o linie, ce i s-a întâmplat: pornirea, autentificările, operațiile, erorile. Când un utilizator spune „ieri, pe la prânz, nu mergea”, jurnalul arată exact ce s-a întâmplat ieri la prânz.

Fiecare linie are momentul, un **nivel** și mesajul. Nivelul spune cât de grav este evenimentul:
- **informație** (`INF`): ceva normal, util pentru a reconstitui o zi de lucru;
- **avertisment** (`AVT`): ceva nereușit, dar tratat (o conexiune căzută, o parolă greșită);
- **eroare** (`ERR`): ceva neprevăzut, care trebuie reparat în cod.

La o eroare se scrie și **stiva de apeluri** (*stack trace*): lista metodelor prin care a trecut programul până la eroare, cu fișierul și linia fiecăreia. Din ea se vede unde trebuie căutată greșeala.

Jurnalul are trei reguli:
- **nu oprește niciodată aplicația**: dacă nu se poate scrie (disc plin, fișier blocat), linia se pierde, dar bibliotecara lucrează mai departe;
- **nu crește la nesfârșit**: un fișier pe zi, iar fișierele vechi se șterg;
- **nu conține secrete**: nicio parolă, niciun șir de conexiune complet, cât mai puține date personale.

Pentru aplicații mari există biblioteci de jurnalizare (`Microsoft.Extensions.Logging`, Serilog, NLog). Ele scriu în fișiere, în baze de date sau în servicii de monitorizare. Pentru o aplicație desktop cu un singur fișier de jurnal ne ajung câteva zeci de linii, fără o dependență nouă.

### În proiect

`FileLog` (`src/ELibrary.Core/Logging/FileLog.cs`) este în `ELibrary.Core`, deci se testează fără ferestre și fără bază. Linia are un format fix, independent de setările Windows (`InvariantCulture`):

```csharp
public static string FormatLine(DateTime time, LogLevel level, string message, Exception? exception = null)
{
    string code = level switch { LogLevel.Information => "INF", LogLevel.Warning => "AVT", _ => "ERR" };
    string line = $"{time.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture)} [{code}] {message}";
    // exceptia cu tipul, mesajul si stiva de apeluri (ToString), pe randurile urmatoare
    return exception is null ? line : line + Environment.NewLine + exception;
}
```

Scrierea adaugă linia la fișierul zilei (`elibrary-2026-12-10.log`):

```csharp
lock (_lock)
{
    System.IO.Directory.CreateDirectory(Directory);
    // FileShare.ReadWrite: fisierul se poate citi (si scrie de alta instanta a aplicatiei) in acelasi timp
    using var stream = new FileStream(FileFor(now), FileMode.Append, FileAccess.Write, FileShare.ReadWrite);
    byte[] bytes = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false).GetBytes(text);
    stream.Write(bytes);
}
```

- `lock` lasă un singur fir de execuție să scrie la un moment dat. Din Lucrarea 11, aplicația are mai multe fire, iar două linii scrise în același timp s-ar amesteca.
- `FileShare.ReadWrite` permite deschiderea jurnalului în Notepad cât timp aplicația merge.
- Totul este într-un `try` care prinde `IOException` și `UnauthorizedAccessException` și nu face nimic: jurnalul nu are voie să oprească aplicația.

`DeleteOldFiles()` șterge fișierele mai vechi de 30 de zile și se apelează o dată, la pornire.

Jurnalul este în `%LOCALAPPDATA%\eLibrary\jurnal` (de exemplu `C:\Users\<utilizator>\AppData\Local\eLibrary\jurnal`). Folderul aplicației nu este potrivit: instalată în `C:\Program Files`, aplicația nu are voie să scrie acolo. Alt folder se alege în `appsettings.json`, cu setarea `Jurnal:Folder`, sau cu variabila de mediu `ELIB_Jurnal__Folder` (Lucrarea 3). Meniul **Ajutor → Jurnalul aplicației...** deschide folderul în Explorer.

### Rezultat

Jurnalul unei sesiuni reale a aplicației publicate (secțiunea 13.7), pe baza de test. Sorin Toma greșește întâi parola, se autentifică, încearcă să prelungească un împrumut restant și închide aplicația:

```text
2026-12-10 22:30:59.621 [INF] Pornire eLibrary 1.0.0 (.NET 10.0.11, Windows 10.0.26300.0)
2026-12-10 22:30:59.762 [INF] Baza de date: USER ID=bib_6403_1;PASSWORD=*****;DATA SOURCE=localhost:1524/XEPDB1
2026-12-10 22:31:03.704 [AVT] Autentificare esuata: 'sorin.toma' (WrongCredentials)
2026-12-10 22:31:04.108 [INF] Autentificare reusita: sorin.toma (bibliotecar)
2026-12-10 22:31:12.041 [INF] sorin.toma: LoansForm: refuzat: Împrumutul este restant și nu mai poate fi prelungit.
2026-12-10 22:31:20.263 [INF] sorin.toma: Inchidere eLibrary
```

## 13.4 Ce scriem în jurnal și ce nu

### Teorie

Un jurnal prea sărac nu ajută; unul prea bogat nu se mai poate citi și poate deveni el însuși o problemă de securitate. Regula practică: se scriu evenimentele care **schimbă ceva** (un împrumut, o carte nouă, o penalitate încasată) și cele care **nu au mers**. Nu se scriu căutările și deschiderea ferestrelor.

Nu orice eșec este o eroare. Când pachetul PL/SQL refuză un împrumut pentru un cititor cu penalități, aplicația funcționează corect: e o regulă a bibliotecii. Acestea sunt informații. O conexiune căzută sau o constrângere încălcată sunt avertismente, cu stiva de apeluri. O excepție pe care n-a prins-o nimeni este o eroare.

Datele personale (Regulamentul general privind protecția datelor, GDPR) se scriu doar dacă sunt necesare. În jurnal apare cheia cititorului (`cititorul 17`), nu emailul sau numele lui; cine repară aplicația găsește restul în bază.

### În proiect

`AppLog` (`src/ELibrary.App/AppLog.cs`) este jurnalul aplicației Windows: un `FileLog` comun tuturor ferestrelor, care pune în fața fiecărei linii utilizatorul autentificat (`sorin.toma: ...`).

Toate ferestrele tratau erorile cu `DatabaseErrors.Describe(ex)`, care dădea mesajul pentru utilizator. Acum apelează `AppLog.Failure(this, ex)`, care face același lucru și, în plus, scrie în jurnal:

```csharp
public static string Failure(Form form, Exception exception)
{
    string message = DatabaseErrors.Describe(exception);
    if (DatabaseErrors.IsApplicationError(exception))
        Log.Info($"{Prefix}{form.Name}: refuzat: {message}");
    else
        Log.Warning($"{Prefix}{form.Name}: {message}", exception);
    return message;
}
```

Operațiile reușite se scriu în ferestrele lor, după apelul la bază. De exemplu, în `LendForm`:

```csharp
_loans.Lend(codeTextBox.Text, reader.Email!, AppSession.LibrarianId);
AppLog.Info($"Imprumut: exemplarul {codeTextBox.Text.Trim().ToUpperInvariant()}, cititorul {reader.Id}");
```

La autentificare se scrie numele introdus, niciodată parola. Șirul de conexiune se scrie prin `SafeDescription()` (Lucrarea 3), care ascunde parola.

### Rezultat

Liniile 3–5 din jurnalul de mai sus. Încercarea greșită este un avertisment (de mai multe ori la rând ar putea fi un atac). Prelungirea refuzată este o informație, fără stivă de apeluri: regula este în pachet, iar aplicația a făcut ce trebuia.

## 13.5 Plasa de siguranță: excepțiile neprinse

### Teorie

O excepție pe care nu o prinde niciun `catch` urcă până la bucla de mesaje a ferestrelor (`Application.Run`). În mod implicit, Windows Forms arată atunci o fereastră tehnică, cu butoanele „Continue” și „Quit”, sau închide aplicația. Bibliotecara pierde ce scria, iar nimeni nu află de ce.

O aplicație livrată are o **plasă de siguranță** (*global exception handler*): un singur loc în care ajung toate excepțiile neprinse. Acolo excepția se scrie în jurnal, iar utilizatorul vede un mesaj și alege dacă lucrează mai departe.

În Windows Forms sunt trei căi prin care o excepție poate scăpa:
- `Application.ThreadException`: excepțiile din handlerele evenimentelor ferestrelor, de pe firul ferestrelor. Aici ajung și cele din metodele `async void` (Lucrarea 11). Aplicația poate continua.
- `AppDomain.CurrentDomain.UnhandledException`: excepțiile de pe alte fire. Aplicația se închide oricum; putem doar scrie în jurnal.
- `TaskScheduler.UnobservedTaskException`: un `Task` eșuat pe care nu l-a așteptat nimeni (un `await` uitat). Altfel, excepția s-ar pierde fără urmă.

Plasa de siguranță nu înlocuiește `try`/`catch` din ferestre. Erorile previzibile (baza indisponibilă, o regulă a bibliotecii) se tratează acolo unde apar, cu un mesaj potrivit. Plasa prinde doar ce n-am prevăzut, adică greșelile din cod.

### În proiect

`ErrorHandling.Install()` (`src/ELibrary.App/ErrorHandling.cs`) se apelează în `Program.Main`, înainte de prima fereastră. `SetUnhandledExceptionMode` aruncă o excepție dacă există deja o fereastră:

```csharp
Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
Application.ThreadException += (_, e) => ShowUnexpected(e.Exception);

AppDomain.CurrentDomain.UnhandledException += (_, e) =>
    AppLog.Error("Eroare fatala, aplicatia se inchide",
                 e.ExceptionObject as Exception ?? new Exception(e.ExceptionObject?.ToString()));

TaskScheduler.UnobservedTaskException += (_, e) =>
{
    AppLog.Error("Eroare intr-un Task neasteptat", e.Exception);
    e.SetObserved();
};
```

`ShowUnexpected` scrie eroarea în jurnal și deschide fereastra `ErrorForm`. Fereastra arată mesajul excepției, locul jurnalului (un link care deschide folderul cu fișierul selectat) și detaliile tehnice. Butonul **Continuă lucrul** închide fereastra de eroare; **Închide aplicația** apelează `Application.Exit()`.

Stiva de apeluri are numele fișierelor și numerele liniilor doar dacă există informațiile de depanare (fișierele `.pdb`). Le includem în fiecare `.dll` și `.exe`, cu `<DebugType>embedded</DebugType>` (secțiunea 13.6). Astfel, stiva are numere de linie și în aplicația publicată.

### Rezultat

Plasa de siguranță a găsit o greșeală reală în aplicație. `ReportsForm` salvează raportul lunar în CSV (Lucrarea 10) și prindea doar `IOException`, pentru cazul în care fișierul este deschis în Excel. Salvarea într-un folder fără drept de scriere aruncă însă `UnauthorizedAccessException`, care nu este o `IOException`. Excepția a scăpat din fereastră și a ajuns la plasa de siguranță:

![Fereastra unei erori neprevăzute](img/13-eroare.png)

Captura a fost făcută cu instrumentul `scripts/Capturi`, care a apelat direct salvarea (`SaveCsv`) cu fișierul `C:\Windows\raport-lunar.csv`. De aceea, sub `ReportsForm.SaveCsv` apar metode din `System.Reflection`. În aplicație, acolo ar fi apărut `exportButton_Click`.

Stiva de apeluri spune exact unde este problema: `ReportsForm.SaveCsv`, cu fișierul și linia. Corectura este un `catch` pentru ambele tipuri de excepții, cu mesajul obișnuit pentru utilizator:

```csharp
catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
{
    // IOException: de exemplu, fisierul este deschis in Excel;
    // UnauthorizedAccessException: folder fara drept de scriere (gasita in jurnal, Lucrarea 13)
    MessageBox.Show(this, "Fișierul nu a putut fi salvat: " + AppLog.Failure(this, ex), "Rapoarte",
        MessageBoxButtons.OK, MessageBoxIcon.Error);
}
```

După corectură, aceeași salvare arată mesajul „Fișierul nu a putut fi salvat: Access to the path ... is denied.” și scrie un avertisment în jurnal. Fereastra de eroare nu mai apare. Acesta este rostul plasei de siguranță: aplicația nu se închide, iar greșeala ajunge la programator cu tot ce trebuie ca să fie reparată.

## 13.6 Versiunea aplicației

### Teorie

Fiecare livrare a unei aplicații are o **versiune**. Când un utilizator raportează o problemă, prima întrebare este „ce versiune aveți?”. Convenția obișnuită este **versionarea semantică** (*Semantic Versioning*, `MAJOR.MINOR.PATCH`):
- `PATCH` crește la o corectură (1.0.0 → 1.0.1);
- `MINOR` crește la o funcție nouă, compatibilă cu ce exista (1.0.1 → 1.1.0);
- `MAJOR` crește la o schimbare incompatibilă, de exemplu o bază de date cu altă structură (1.1.0 → 2.0.0).

Versiunea 1.0.0 înseamnă prima versiune livrată. Până acum aplicația avea 0.1.0: „în dezvoltare”.

### În proiect

Versiunea este în `Directory.Build.props` (Lucrarea 1), comună tuturor proiectelor din soluție:

```xml
<Version>1.0.0</Version>
<DebugType>embedded</DebugType>
<Company>Universitatea Tehnica Gheorghe Asachi din Iasi</Company>
<Product>eLibrary</Product>
```

Proiectul aplicației adaugă descrierea care apare în Windows (`<AssemblyTitle>` din `ELibrary.App.csproj`). Fereastra principală și jurnalul citesc versiunea din `Application.ProductVersion`. SDK-ul .NET adaugă acolo, după `+`, codul commit-ului git din care s-a compilat aplicația (`1.0.0+3f2a...`). Este util pentru noi, dar utilizatorul vede doar partea dinaintea semnului `+`.

### Rezultat

Proprietățile fișierului `ELibrary.App.exe` publicat (clic dreapta → **Proprietăți → Detalii**, sau `(Get-Item ELibrary.App.exe).VersionInfo` în PowerShell): versiunea fișierului 1.0.0.0, versiunea produsului 1.0.0, produsul eLibrary, compania Universitatea Tehnica Gheorghe Asachi din Iasi. În bara de stare a ferestrei principale apare „versiunea 1.0.0”.

## 13.7 Publicarea aplicației

### Teorie

`dotnet run` compilează și pornește aplicația pe calculatorul programatorului, unde există SDK-ul .NET. Pe calculatorul bibliotecii se copiază rezultatul unei **publicări** (`dotnet publish`): aplicația compilată în configurația `Release` (optimizată), împreună cu tot ce îi trebuie.

Două alegeri:
- **dependentă de runtime** (*framework-dependent*): se copiază doar aplicația, iar pe calculator trebuie instalat .NET 10 Desktop Runtime. Rezultatul este mic.
- **autonomă** (*self-contained*): .NET este inclus în aplicație, iar pe calculator nu trebuie instalat nimic. Rezultatul este mare.

**Un singur fișier** (*single-file*) pune aplicația, bibliotecile ei (ODP.NET, configurarea) și, la varianta autonomă, .NET într-un singur `.exe`. Se copiază și se actualizează ușor. Fișierul se poate și comprima: este mai mic, dar pornește puțin mai încet, pentru că se decomprimă la fiecare pornire.

### În proiect

Setările publicării sunt într-un **profil de publicare** (`src/ELibrary.App/Properties/PublishProfiles/win-x64.pubxml`), ca să nu le scriem de fiecare dată în linia de comandă:

```xml
<Configuration>Release</Configuration>
<RuntimeIdentifier>win-x64</RuntimeIdentifier>
<!-- .NET inclus in executabil: pe calculatorul bibliotecii nu trebuie instalat nimic -->
<SelfContained>true</SelfContained>
<PublishSingleFile>true</PublishSingleFile>
<IncludeNativeLibrariesForSelfExtract>true</IncludeNativeLibrariesForSelfExtract>
<!-- fisierul se comprima: mai mic, pornire putin mai lenta -->
<EnableCompressionInSingleFile>true</EnableCompressionInSingleFile>
<PublishDir>..\..\publish\win-x64\</PublishDir>
```

`RuntimeIdentifier` (`win-x64`) alege sistemul: Windows pe 64 de biți. Comanda este:

```powershell
dotnet publish src/ELibrary.App -p:PublishProfile=win-x64
```

`appsettings.json` rămâne lângă `.exe`, nu în el, ca șirul de conexiune să se poată schimba fără o nouă publicare. Folderul `publish/` este în `.gitignore`: rezultatul compilării nu se pune în repository.

### Rezultat

Publicarea durează aproximativ 30 de secunde. În `publish/win-x64` rămân două fișiere: `ELibrary.App.exe` și `appsettings.json` (125 de octeți). Am publicat aplicația în trei variante și am măsurat dimensiunea executabilului:

| Varianta | Dimensiunea `ELibrary.App.exe` | Pe calculatorul bibliotecii |
|---|---:|---|
| autonomă, comprimată (profilul nostru) | 54,9 MB | nimic de instalat |
| autonomă, necomprimată | 122,8 MB | nimic de instalat |
| dependentă de runtime | 6,9 MB | .NET 10 Desktop Runtime |

Comprimarea este permisă doar la varianta autonomă. Pentru varianta dependentă de runtime, SDK-ul oprește publicarea cu eroarea `NETSDK1176`.

Jurnalul din secțiunea 13.3 provine din executabilul publicat, pornit cu variabilele `ELIB_ConnectionStrings__Biblioteca` (baza de test) și `ELIB_Jurnal__Folder`.

## 13.8 Capcane frecvente

> [!WARNING]
> **Atenție**
>
> - **`catch (Exception) { }` peste tot**, „ca să nu crape”: eroarea dispare fără urmă, iar aplicația continuă cu date greșite. Se prind excepțiile previzibile; restul ajunge la plasa de siguranță.
> - **Parole în jurnal**: o linie `Autentificare: sorin.toma / Biblioteca2026` scrisă „temporar, pentru depanare” rămâne în fișiere luni de zile.
> - **Jurnalul în folderul aplicației**: în `C:\Program Files` aplicația nu are drept de scriere.
> - **Un jurnal care aruncă excepții**: dacă scrierea eșuează, aplicația nu trebuie să se oprească din cauza jurnalului.
> - **`SetUnhandledExceptionMode` după crearea unei ferestre**: aruncă `InvalidOperationException`.
> - **Prinderea doar a `IOException`** la scrierea unui fișier: lipsa dreptului de scriere aruncă `UnauthorizedAccessException`.
> - **Livrarea din `bin/Debug`**: cod neoptimizat și fișiere împrăștiate. Se livrează rezultatul lui `dotnet publish`.

## 13.9 Testează

1. Rulați testele: `powershell -ExecutionPolicy Bypass -File tests/ruleaza.ps1` (230 de teste). `FileLogTests` verifică formatul liniilor, 200 de scrieri în paralel, diacriticele, ștergerea fișierelor vechi și faptul că un folder imposibil de creat nu oprește aplicația. `SolutionStructureTests` verifică versiunea și profilul de publicare.
2. Porniți aplicația, faceți un împrumut și o returnare, apoi deschideți **Ajutor → Jurnalul aplicației...** și citiți fișierul zilei.
3. Opriți baza de lucru (`docker compose stop`) cu aplicația pornită și căutați ceva în catalog. Găsiți avertismentul în jurnal, apoi reporniți baza (`docker compose start`).
4. Publicați aplicația: `dotnet publish src/ELibrary.App -p:PublishProfile=win-x64`. Porniți `publish\win-x64\ELibrary.App.exe` și verificați versiunea în bara de stare și în proprietățile fișierului.
5. Copiați folderul `publish\win-x64` pe un alt calculator Windows, fără .NET instalat. Modificați în `appsettings.json` adresa serverului Oracle și porniți aplicația.

## 13.10 Lucrează singur

Pornind de la `etapa-13`, pregătiți predarea proiectului:
- un manual de utilizare pentru bibliotecari (Anexa B), cu capturile ferestrelor;
- un fișier `CHANGELOG.md` cu versiunile aplicației;
- un script care rulează testele, publică aplicația și o împachetează într-o arhivă `zip`, gata de copiat pe calculatoarele bibliotecii.

Verificați cu testele din `etapa-14`.

## 13.11 Verificați-vă înțelegerea

> [!NOTE]
> **Verificați-vă înțelegerea**
>
> 1. De ce o prelungire refuzată se scrie în jurnal ca informație, iar o conexiune căzută ca avertisment?
> 2. De ce `FileLog.Write` folosește `lock`?
> 3. Ce s-ar fi întâmplat cu salvarea raportului în `C:\Windows` fără plasa de siguranță?
> 4. De ce plasa de siguranță nu înlocuiește blocurile `try`/`catch` din ferestre?
> 5. Biblioteca are 20 de calculatoare cu .NET 10 Desktop Runtime deja instalat. Ce variantă de publicare ați alege?

<details>
<summary>Răspunsuri</summary>

**1.** Refuzul este o regulă a bibliotecii, aplicată corect de pachetul PL/SQL: nu este nimic de reparat. Conexiunea căzută este o problemă de mediu (server oprit, rețea), pe care cineva trebuie să o investigheze. De aceea are și stiva de apeluri.

**2.** Aplicația are mai multe fire de execuție (Lucrarea 11). Fără `lock`, două fire care scriu în același timp ar putea amesteca liniile sau ar putea găsi fișierul deschis de celălalt.

**3.** Windows Forms ar fi arătat fereastra lui tehnică, cu „Continue” și „Quit”, sau ar fi închis aplicația. În jurnal nu ar fi rămas nimic.

**4.** Plasa de siguranță nu știe ce făcea utilizatorul și nu poate da un mesaj potrivit („cititorul are penalități neachitate”). Fereastra știe. Plasa prinde doar greșelile din cod, care trebuie reparate.

**5.** Varianta dependentă de runtime: un executabil de aproximativ 7 MB, care se copiază și se actualizează mai repede. Varianta autonomă rămâne utilă pe calculatoarele fără .NET.

</details>

## 13.12 Ce s-a schimbat

```powershell
git diff --stat etapa-12 etapa-13
```

Etapa adaugă:
- în `ELibrary.Core`: jurnalul `Logging/FileLog`;
- în `ELibrary.App`: `AppLog` (jurnalul ferestrelor), `ErrorHandling` și fereastra `ErrorForm`, meniul **Ajutor → Jurnalul aplicației...**, setarea `Jurnal:Folder`, profilul de publicare `win-x64.pubxml`;
- în ferestre: `AppLog.Failure` în locul lui `DatabaseErrors.Describe`, liniile de jurnal pentru operații și corectura salvării raportului (`ReportsForm.SaveCsv`);
- în `Directory.Build.props`: versiunea 1.0.0 și informațiile de depanare incluse (`DebugType embedded`);
- testele `FileLogTests` și verificările versiunii și ale profilului de publicare.
