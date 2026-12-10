# Lucrarea 12. Autentificare și roluri

> [!IMPORTANT]
> **Obiectivele lucrării**
>
> - păstrați parolele în siguranță: hash cu sare, calculat lent (PBKDF2);
> - construiți o autentificare care nu dă indicii unui atacator;
> - afișați o fereastră de autentificare înaintea ferestrei principale;
> - limitați funcțiile aplicației după rolul utilizatorului.

## 12.1 Obiectivul etapei

Până acum, oricine pornea aplicația lucra pe numele bibliotecarei Avram Laura (`AppSession`, Lucrarea 7). De acum, aplicația pornește cu o fereastră de autentificare. Fiecare bibliotecar are un cont, iar împrumuturile se înregistrează pe numele celui autentificat.

Conturile au două roluri. **Bibliotecarul** caută în catalog și lucrează cu cititorii și împrumuturile. **Administratorul** poate, în plus, să adauge cărți, să șteargă cititori și să vadă rapoartele.

## 12.2 Ce trebuie să știi dinainte

> [!NOTE]
> **Înainte de a începe**
>
> Porniți de la `etapa-11`. Recitiți metodele asincrone și capcana `Task.Run` (secțiunile 11.4 și 11.8), constrângerile `CHECK` și `UNIQUE` (Lucrarea 6) și tabela `bibliotecari` din Anexa A.

Pe o bază de lucru creată înainte de această etapă, rulați o dată `sql/04_utilizatori.sql` (SQL Developer, F5). Un container nou îl rulează singur, la prima pornire.

## 12.3 Parolele: hash, sare și calcul lent

### Teorie

O aplicație nu păstrează niciodată parolele **în clar**. Dacă baza de date ajunge pe mâna altcuiva (o copie de siguranță pierdută, un cont compromis), toate parolele ar fi citite direct. Iar mulți utilizatori folosesc aceeași parolă și în alte locuri.

Nici criptarea nu este soluția: ce se criptează se poate decripta, cu cheia păstrată tot undeva pe server. Se păstrează un **hash** al parolei. Un hash este rezultatul unei funcții „într-un singur sens”: din parolă se calculează ușor, dar din hash nu se poate afla parola. La autentificare, aplicația calculează hash-ul parolei scrise și îl compară cu cel păstrat.

Mai sunt necesare două lucruri:
- **Sarea** (*salt*): un șir aleator, diferit pentru fiecare cont, adăugat parolei înainte de calcul. Fără sare, două conturi cu aceeași parolă ar avea același hash. Un atacator ar putea folosi și tabele precalculate cu hash-urile parolelor uzuale (*rainbow tables*). Sarea nu este secretă: se păstrează lângă hash.
- **Calculul lent**: o funcție de hash obișnuită (SHA-256) se calculează de miliarde de ori pe secundă pe o placă grafică, deci parolele scurte se ghicesc încercându-le pe toate. **PBKDF2** (*Password-Based Key Derivation Function 2*) repetă calculul de un număr de ori ales de noi (iterații). Recomandarea OWASP din 2023 pentru PBKDF2 cu SHA-256 este de 600 000 de iterații. Utilizatorul așteaptă o fracțiune de secundă o singură dată, la autentificare, dar un atacator așteaptă la fel pentru fiecare parolă încercată.

### În proiect

`PasswordHasher` (`src/ELibrary.Core/Security/PasswordHasher.cs`) folosește implementarea PBKDF2 din .NET (`Rfc2898DeriveBytes.Pbkdf2`, din `System.Security.Cryptography`), deci nicio dependență nouă. Rezultatul este un singur text, cu toate datele necesare verificării: algoritmul, iterațiile, sarea și hash-ul.

```csharp
public static string Hash(string password) =>
    Hash(password, RandomNumberGenerator.GetBytes(SaltSize), DefaultIterations);

public static string Hash(string password, byte[] salt, int iterations)
{
    byte[] hash = Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(password), salt, iterations,
                                            HashAlgorithmName.SHA256, HashSize);
    return string.Join('$', Algorithm, iterations.ToString(CultureInfo.InvariantCulture),
                       Convert.ToBase64String(salt), Convert.ToBase64String(hash));
}
```

Sarea vine din `RandomNumberGenerator`, generatorul criptografic al sistemului, nu din `Random`. Valorile din `Random` sunt previzibile.

Verificarea recalculează hash-ul cu sarea și iterațiile păstrate și îl compară cu `CryptographicOperations.FixedTimeEquals`. O comparație obișnuită se oprește la primul octet diferit, iar din durata ei s-ar putea afla câți octeți de la început se potrivesc. Comparația în timp constant parcurge întotdeauna toți octeții:

```csharp
byte[] actual = Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(password), salt, iterations,
                                          HashAlgorithmName.SHA256, expected.Length);
return CryptographicOperations.FixedTimeEquals(actual, expected);
```

Păstrarea iterațiilor în text permite creșterea lor mai târziu. Hash-urile vechi se verifică în continuare cu numărul lor de iterații.

### Rezultat

Hash-urile celor patru conturi de laborator au fost calculate cu `PasswordHasher.Hash`. Toate conturile au aceeași parolă, `Biblioteca2026`, dar hash-urile sunt complet diferite, pentru că sarea diferă:

```text
laura.avram  PBKDF2-SHA256$600000$4+Dv9pvdkrNcC/gOIbNf3w==$fnmBWCpPTzIB54HmMp5jLM7Rw4eSAgtI/ZNoqDWfTVo=
sorin.toma   PBKDF2-SHA256$600000$XZ88ei7E4pkDz1StdWt5IQ==$liaRJY+8JxDKzawM/vFB0rfXPtYHj5bDnpGA8yubKJY=
```

Cât costă calculul, pe calculatorul de test:

```text
Verify corect: True, 575 ms
Verify gresit: False, 621 ms
1000 de verificari cu 1 iteratie: 21 ms
```

Cu o singură iterație, un atacator verifică aproape 50 000 de parole pe secundă. Cu 600 000 de iterații, cam două pe secundă, pe același procesor.

Testul `SecurityTests.Pbkdf2_MatchesTheRfc7914TestVector` compară rezultatul cu valoarea oficială din standardul RFC 7914 (parola `passwd`, sarea `salt`, o iterație). Așa știm că folosim algoritmul corect, nu doar că rezultatul „pare” un hash.

## 12.4 Tabela utilizatorilor

### Teorie

Un cont al aplicației aparține unei persoane, aici unui bibliotecar. Tabela conturilor păstrează numele de utilizator, hash-ul parolei, rolul și starea contului. Constrângerile bazei garantează regulile, oricine ar scrie în tabelă: numele de utilizator este unic și scris cu litere mici, rolul are doar valorile permise, un bibliotecar are cel mult un cont.

### În proiect

`sql/04_utilizatori.sql` (Anexa A):

```sql
CREATE TABLE utilizatori (
  pk_utilizator        NUMBER GENERATED BY DEFAULT ON NULL AS IDENTITY,
  nume_utilizator      VARCHAR2(30)  NOT NULL,
  hash_parola          VARCHAR2(200) NOT NULL,
  rol                  VARCHAR2(20)  NOT NULL,
  pk_bibliotecar       NUMBER        NOT NULL,
  activ                NUMBER(1)     DEFAULT 1 NOT NULL,
  incercari_esuate     NUMBER(2)     DEFAULT 0 NOT NULL,
  ultima_autentificare DATE,
  CONSTRAINT pk_utilizatori             PRIMARY KEY (pk_utilizator),
  CONSTRAINT uk_utilizatori_nume        UNIQUE (nume_utilizator),
  CONSTRAINT uk_utilizatori_bibliotecar UNIQUE (pk_bibliotecar),
  CONSTRAINT fk_utilizatori_bibliotecar FOREIGN KEY (pk_bibliotecar) REFERENCES bibliotecari (pk_bibliotecar),
  CONSTRAINT ck_utilizatori_nume        CHECK (nume_utilizator = LOWER(TRIM(nume_utilizator))),
  CONSTRAINT ck_utilizatori_rol         CHECK (rol IN ('BIBLIOTECAR', 'ADMINISTRATOR')),
  ...
);
```

Avram Laura, șefa bibliotecii, este administrator. Toma Sorin și Neagu Carmen sunt bibliotecari. Contul lui Dobre Florin este inactiv (`activ = 0`): angajatul a plecat, dar contul rămâne, pentru că numele lui apare în istoricul împrumuturilor.

> [!WARNING]
> **Atenție**
>
> Conturile de laborator au toate parola `Biblioteca2026`, scrisă în comentariul scriptului și în README, ca să puteți porni aplicația. Într-o aplicație reală, parola inițială se transmite separat și se schimbă la prima autentificare.

### Rezultat

Pe baza de lucru, după rularea scriptului:

```text
NUME_UTILIZATOR 	       ROL			 ACTIV
------------------------------ -------------------- ----------
carmen.neagu		       BIBLIOTECAR		     1
florin.dobre		       BIBLIOTECAR		     0
laura.avram		       ADMINISTRATOR		     1
sorin.toma		       BIBLIOTECAR		     1
```

## 12.5 Autentificarea fără indicii pentru atacator

### Teorie

O autentificare corectă nu spune mai mult decât „da” sau „nu”:
- **același mesaj** pentru utilizator inexistent, parolă greșită și cont inactiv. Un mesaj ca „utilizatorul nu există” l-ar ajuta pe atacator să afle întâi numele conturilor;
- **aceeași durată**: dacă pentru un nume inexistent aplicația ar răspunde imediat, iar pentru unul existent după 0,6 s (calculul PBKDF2), durata ar trăda numele. Pentru un utilizator inexistent verificăm totuși parola, cu un hash „fals”;
- **blocarea după prea multe încercări**: după 5 parole greșite la rând, contul se blochează până îl deblochează un administrator. Ghicirea prin încercări repetate (*brute force*) devine imposibilă.

Mai este un detaliu, legat de Lucrarea 11. Calculul PBKDF2 nu așteaptă rețeaua, ci ține procesorul ocupat. Un `await` pe o metodă asincronă nu ajută aici: nu există nicio operație de intrare/ieșire de așteptat. Pentru calcul, locul corect al lui `Task.Run` este să mute lucrul pe un fir din *thread pool*, ca firul ferestrei să rămână liber.

### În proiect

`AuthenticationRepository.SignInAsync` (`src/ELibrary.Data/AuthenticationRepository.cs`) citește contul după nume. Numele este normalizat de baza de date, cu `LOWER(TRIM(:nume))`, deci „ Laura.Avram ” găsește contul `laura.avram`. Apoi verifică parola, chiar dacă nu a găsit contul:

```csharp
SignedInUser? user = null;
string storedHash = PasswordHasher.DummyHash;
...
// PBKDF2 tine procesorul ocupat ~0,5 s: il rulam pe un fir din thread pool (Task.Run),
// nu pe firul ferestrei. Pentru un utilizator inexistent verificam hash-ul "fals",
// ca raspunsul sa dureze la fel.
bool passwordOk = await Task.Run(() => PasswordHasher.Verify(password, storedHash), cancellationToken)
                            .ConfigureAwait(false);

if (user is null || !active) return new SignInResult(SignInStatus.WrongCredentials);
if (failedAttempts >= MaxFailedAttempts) return new SignInResult(SignInStatus.Locked);
```

O parolă greșită crește numărul de încercări eșuate, iar o autentificare reușită îl readuce la zero și notează momentul:

```csharp
if (!passwordOk)
{
    command.CommandText = "UPDATE utilizatori SET incercari_esuate = incercari_esuate + 1 WHERE pk_utilizator = :id";
    await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    return new SignInResult(failedAttempts + 1 >= MaxFailedAttempts ? SignInStatus.Locked : SignInStatus.WrongCredentials);
}

command.CommandText = "UPDATE utilizatori SET incercari_esuate = 0, ultima_autentificare = SYSDATE WHERE pk_utilizator = :id";
```

`incercari_esuate = incercari_esuate + 1` face creșterea în baza de date, într-o singură comandă. Două încercări simultane nu se pot suprascrie una pe alta.

Mesajele sunt în `SignInResult.Message`: același text pentru toate cazurile de eșec, cu excepția contului blocat. Mesajul de blocare dezvăluie că acel cont există. Este un compromis acceptat: utilizatorul blocat trebuie să știe de ce nu mai poate intra.

### Rezultat

Durata autentificării, măsurată pe baza de test:

```text
sorin.toma    Biblioteca2026  Success           633 ms
sorin.toma    parola123       WrongCredentials  620 ms
ion.popescu   parola123       WrongCredentials  575 ms
florin.dobre  Biblioteca2026  WrongCredentials  563 ms
```

Un utilizator inexistent (`ion.popescu`) și un cont inactiv primesc același răspuns, în aproximativ același timp, ca o parolă greșită. Testul `FiveWrongPasswords_LockTheAccount` verifică blocarea: primele patru încercări greșite dau `WrongCredentials`, a cincea dă `Locked`, iar după aceea nici parola corectă nu mai deschide contul.

## 12.6 Fereastra de autentificare

### Teorie

Fereastra de autentificare este **modală** și se afișează înaintea ferestrei principale, direct din `Main`. Dacă utilizatorul renunță, aplicația se închide fără să deschidă fereastra principală. Utilizatorul autentificat se păstrează în sesiune (`AppSession`) pentru restul rulării.

Câteva detalii obișnuite într-o astfel de fereastră:
- parola se afișează cu buline (`UseSystemPasswordChar`);
- după o parolă greșită, câmpul parolei se golește și primește focusul;
- un avertisment apare când **Caps Lock** este activat, cauza frecventă a unei parole „greșite”;
- cât timp se verifică parola, câmpurile și butoanele sunt dezactivate, iar fereastra nu se poate închide.

### În proiect

`Program.Main` (`src/ELibrary.App/Program.cs`):

```csharp
// autentificarea: fereastra modala, inaintea ferestrei principale (Lucrarea 12)
using (var login = new LoginForm(database))
{
    if (login.ShowDialog() != DialogResult.OK || login.User is null) return;
    AppSession.SignIn(login.User);
}

Application.Run(new MainForm(database));
```

`LoginForm` (`src/ELibrary.App/LoginForm.cs`) folosește metoda asincronă, ca în Lucrarea 11. La succes, setarea `DialogResult` închide fereastra modală:

```csharp
SignInResult result = await _authentication.SignInAsync(userNameTextBox.Text, passwordTextBox.Text);
if (result.Status == SignInStatus.Success)
{
    User = result.User;
    _busy = false;
    DialogResult = DialogResult.OK;   // inchide fereastra modala
    return;
}
ShowError(result.Message);
```

`AppSession` (`src/ELibrary.App/AppSession.cs`) păstrează utilizatorul. `LibrarianId` și `LibrarianName`, folosite de fereastra de împrumut din Lucrarea 7, vin acum din contul autentificat:

```csharp
public static SignedInUser? User { get; private set; }
public static void SignIn(SignedInUser user) => User = user;
public static int LibrarianId => Current.LibrarianId;
public static string LibrarianName => Current.FullName;
```

### Rezultat

Fereastra de autentificare, apoi aceeași fereastră după o parolă scrisă cu literă mică la început:

![Fereastra de autentificare](img/12-autentificare.png)

![Parolă greșită](img/12-autentificare-eroare.png)

## 12.7 Roluri și permisiuni

### Teorie

**Autentificarea** răspunde la întrebarea „cine ești?”. **Autorizarea** răspunde la „ce ai voie să faci?”. Un **rol** grupează permisiunile unei categorii de utilizatori.

Codul ferestrelor întreabă de **permisiuni**, nu de roluri: `Can(Permission.ViewReports)`, nu `Role == Administrator`. Legătura dintre roluri și permisiuni stă într-un singur tabel. Un rol nou sau o permisiune mutată de la un rol la altul se schimbă acolo, nu în fiecare fereastră.

### În proiect

`Roles` (`src/ELibrary.Core/Security/Roles.cs`):

```csharp
private static readonly Dictionary<UserRole, Permission[]> Granted = new()
{
    [UserRole.Librarian] = [],
    [UserRole.Administrator] = [Permission.AddBooks, Permission.DeleteReaders, Permission.ViewReports],
};

public static bool Allows(this UserRole role, Permission permission) =>
    Granted.TryGetValue(role, out Permission[]? granted) && granted.Contains(permission);
```

Ferestrele ascund ce nu este permis:

```csharp
// MainForm
reportsMenu.Visible = AppSession.Can(Permission.ViewReports);
// CatalogForm
newBookButton.Visible = AppSession.Can(Permission.AddBooks);   // doar administratorul adauga carti
// ReadersForm
deleteButton.Visible = AppSession.Can(Permission.DeleteReaders);   // doar administratorul sterge cititori
```

Bara de stare a ferestrei principale arată utilizatorul și rolul lui.

> [!IMPORTANT]
> **Limita acestei soluții**
>
> Aplicația se conectează la Oracle cu un singur cont, al echipei, iar rolurile sunt verificate doar în aplicație. Cine are șirul de conexiune poate lucra direct în baza de date, ocolind aplicația. O protecție completă verifică drepturile **pe server**: fiecare utilizator cu contul lui Oracle și drepturi date prin `GRANT`, sau un server de aplicație (o interfață web, ca în proiectul HealthMonitor) care singur are acces la bază. Ascunderea butoanelor este o comoditate pentru utilizator, nu o măsură de securitate.

### Rezultat

Fereastra principală pentru bibliotecarul Toma Sorin. Meniul **Rapoarte** lipsește, iar în bara de stare apare „Toma Sorin (bibliotecar)”. Pentru Avram Laura, meniul apare, iar bara arată „Avram Laura (administrator)”:

![Fereastra principală pentru un bibliotecar](img/12-principala-bibliotecar.png)

## 12.8 Capcane frecvente

> [!WARNING]
> **Atenție**
>
> - **Parola în clar** sau „ascunsă” cu o funcție de hash rapidă (MD5, SHA-256 simplu): se ghicește prin încercări pe o placă grafică.
> - **Aceeași sare pentru toți** sau sarea lipsă: conturile cu aceeași parolă au același hash.
> - **`Random` pentru sare**: valorile sunt previzibile. Se folosește `RandomNumberGenerator`.
> - **Mesaje diferite** pentru „utilizator inexistent” și „parolă greșită”, sau **durate diferite**: atacatorul află numele conturilor.
> - **Comparația cu `==` sau `SequenceEqual`** pentru hash-uri: se oprește la primul octet diferit. Se folosește `CryptographicOperations.FixedTimeEquals`.
> - **PBKDF2 pe firul ferestrei**: fereastra îngheață o jumătate de secundă la fiecare încercare.
> - **Rolul verificat doar prin butoane ascunse**: securitatea reală se verifică pe server.

## 12.9 Testează

1. Rulați testele: `powershell -ExecutionPolicy Bypass -File tests/ruleaza.ps1` (220 de teste).
2. Porniți aplicația și autentificați-vă pe rând ca `laura.avram` și `sorin.toma`. Comparați meniurile și butoanele din catalog și din lista cititorilor.
3. Faceți un împrumut ca `sorin.toma`. Verificați în SQL Developer cine apare la acel împrumut: `SELECT pk_bibliotecar FROM imprumuturi ORDER BY pk_imprumut DESC FETCH FIRST 1 ROW ONLY;`
4. Greșiți de cinci ori parola lui `carmen.neagu`, apoi încercați parola corectă. Deblocați contul în SQL Developer: `UPDATE utilizatori SET incercari_esuate = 0 WHERE nume_utilizator = 'carmen.neagu'; COMMIT;`
5. Activați Caps Lock în câmpul parolei.

## 12.10 Lucrează singur

Pornind de la `etapa-12`, pregătiți aplicația pentru livrare:
- un jurnal (*log*) într-un fișier, cu erorile și operațiile importante;
- o tratare globală a excepțiilor neprinse, cu un mesaj prietenos în locul închiderii bruște;
- versiunea 1.0.0;
- publicarea ca un singur fișier executabil, cu `dotnet publish`.

Verificați cu testele din `etapa-13`.

## 12.11 Verificați-vă înțelegerea

> [!NOTE]
> **Verificați-vă înțelegerea**
>
> 1. De ce nu se criptează parolele, ca să poată fi recuperate de administrator?
> 2. Sarea se păstrează în clar, lângă hash. Atunci la ce mai folosește?
> 3. De ce `SignInAsync` verifică o parolă și atunci când utilizatorul nu există?
> 4. De ce aici `Task.Run` este potrivit, deși Lucrarea 11 îl prezenta ca o capcană?
> 5. Un student modifică `Granted` și dă bibliotecarului permisiunea `ViewReports`. Ce alte fișiere trebuie schimbate?

<details>
<summary>Răspunsuri</summary>

**1.** Ce se poate decripta poate fi decriptat și de cine obține cheia. Administratorul nu are nevoie de parola veche: setează una nouă.

**2.** Face ca aceeași parolă să dea hash-uri diferite pentru conturi diferite. Tabelele precalculate devin inutile, iar fiecare cont trebuie atacat separat.

**3.** Pentru ca durata răspunsului să nu arate dacă numele de utilizator există.

**4.** Lucrarea 11 se referea la apelurile la baza de date, care au variante asincrone: acolo `Task.Run` ține degeaba un fir blocat. PBKDF2 este calcul pur: firul chiar lucrează, iar `Task.Run` îl mută de pe firul ferestrei.

**5.** Niciun fișier al aplicației: ferestrele întreabă de permisiune, deci meniul **Rapoarte** apare singur pentru bibliotecari. Se actualizează doar testul `Permissions_ByRole`, care descrie tabelul.

</details>

## 12.12 Ce s-a schimbat

```powershell
git diff --stat etapa-11 etapa-12
```

Etapa adaugă:
- în baza de date: tabela `utilizatori` și conturile de laborator (`sql/04_utilizatori.sql`);
- în `ELibrary.Core`: `Security/PasswordHasher`, rolurile, permisiunile și `SignedInUser`;
- în `ELibrary.Data`: `AuthenticationRepository` (autentificarea, blocarea după 5 încercări);
- în `ELibrary.App`: fereastra `LoginForm`, `AppSession` completat din autentificare și permisiunile în `MainForm`, `CatalogForm`, `ReadersForm`;
- testele `SecurityTests` și `AuthenticationRepositoryTests`; instrumentul de capturi se autentifică înainte de a deschide ferestrele.
