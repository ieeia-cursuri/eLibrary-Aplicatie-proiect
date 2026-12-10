# Lucrarea 7. Împrumuturi și returnări prin pachetul PL/SQL

> [!IMPORTANT]
> **Obiectivele lucrării**
>
> - apelați din C# proceduri și funcții dintr-un pachet PL/SQL (`CommandType.StoredProcedure`);
> - citiți valoarea întoarsă de o funcție (parametrul `ReturnValue`);
> - transformați erorile ridicate cu `RAISE_APPLICATION_ERROR` în mesaje pentru utilizator;
> - lăsați regulile bibliotecii în baza de date, iar aplicația să le folosească fără să le dubleze;
> - testați operații care modifică date și refaceți datele la final.

## 7.1 Obiectivul etapei

Bibliotecarul primește fereastra **Împrumuturi în curs**. Vede împrumuturile nereturnate, cu restanțele primele, și poate **împrumuta** un exemplar, **returna** un exemplar sau **prelungi** un împrumut. Toate cele trei operații apelează procedurile pachetului `pkg_biblioteca`, scris în proiectul eLibrary DB. Aplicația nu verifică ea însăși dacă un exemplar se poate împrumuta: întreabă baza de date și afișează răspunsul.

## 7.2 Ce trebuie să știi dinainte

> [!NOTE]
> **Înainte de a începe**
>
> Porniți de la `etapa-06`. Recitiți în Anexa A (`sql/03_obiecte.sql`) pachetul `pkg_biblioteca`: specificația (ce se poate apela) și corpul (regulile și codurile de eroare `-20201`...`-20208`). Din eLibrary DB: procedurile și excepțiile (Lucrarea 11), pachetele (Lucrarea 12).

Din Lucrarea 6 folosim parametrii de ieșire și traducerea erorilor (`DatabaseErrors`), iar din Lucrarea 5 tabelul legat prin `BindingSource`.

## 7.3 Regulile rămân în baza de date

### Teorie

Regulile unui împrumut sunt multe: exemplarul există, nu este casat sau pierdut, nu este deja împrumutat; cititorul este activ, nu a atins numărul maxim de împrumuturi al categoriei, nu are penalități neplătite; scadența depinde de categorie. Ele se pot scrie în două locuri:

- **în aplicație** (C#): fiecare program care lucrează cu baza (aplicația desktop, un site, un script) trebuie să le repete, iar o greșeală într-unul strică datele tuturor;
- **în baza de date** (PL/SQL): regulile sunt într-un singur loc, se aplică oricui, iar verificarea și modificarea se fac în aceeași tranzacție, cu exemplarul blocat (`SELECT ... FOR UPDATE`), deci doi bibliotecari nu pot împrumuta simultan același exemplar.

În proiectul nostru, regulile sunt deja scrise și testate în `pkg_biblioteca` (PLAN.md, decizia 11). Aplicația devine un **client** al pachetului: trimite operația și afișează rezultatul.

### În proiect

Depozitul `LoanRepository` (`src/ELibrary.Data/LoanRepository.cs`) are câte o metodă pentru fiecare subprogram folosit:

| Metoda C# | Subprogramul PL/SQL | Ce face |
| --- | --- | --- |
| `GetCurrentLoans(text)` | vederea `v_imprumuturi_curente` | lista împrumuturilor în curs |
| `CanBorrow(readerId)` | funcția `poate_imprumuta` | „DA” sau motivul refuzului |
| `Lend(code, email, librarianId)` | procedura `imprumuta` | împrumutul |
| `Return(code)` | procedura `returneaza` | returnarea, cu penalitatea pentru întârziere |
| `Extend(code, days)` | procedura `prelungeste` | mutarea scadenței |

### Rezultat

Fereastra arată cele 13 împrumuturi în curs. Cele 6 restante sunt primele și apar cu roșu.

![Împrumuturile în curs; prelungirea unui împrumut refuzată de pachet](img/07-imprumuturi-prelungire.png)

## 7.4 Apelul unei proceduri stocate

### Teorie

Un subprogram stocat se apelează din ADO.NET cu o comandă specială:

- `CommandType = CommandType.StoredProcedure`;
- `CommandText` = numele subprogramului, eventual cu pachetul: `pkg_biblioteca.imprumuta`;
- câte un parametru pentru fiecare parametru al procedurii, **cu același nume** (`p_cod_inventar`), legat după nume (`BindByName = true`).

ODP.NET transformă comanda într-un bloc anonim, `BEGIN pkg_biblioteca.imprumuta(...); END;`. Am putea scrie direct acest bloc, cu `CommandType.Text`; varianta `StoredProcedure` este mai scurtă și verifică numele parametrilor.

### În proiect

O metodă ajutătoare creează comanda, iar `Lend` adaugă parametrii:

```csharp
private static OracleCommand Procedure(OracleConnection connection, string name)
{
    OracleCommand command = connection.CreateCommand();
    command.CommandType = CommandType.StoredProcedure;
    command.CommandText = name;
    command.BindByName = true;
    return command;
}

public void Lend(string inventoryCode, string readerEmail, int librarianId)
{
    using OracleConnection connection = database.Open();
    using OracleCommand command = Procedure(connection, "pkg_biblioteca.imprumuta");
    command.Parameters.Add("p_cod_inventar", OracleDbType.Varchar2).Value = inventoryCode.Trim().ToUpperInvariant();
    command.Parameters.Add("p_email", OracleDbType.Varchar2).Value = readerEmail.Trim();
    command.Parameters.Add("p_pk_bibliotecar", OracleDbType.Int32).Value = librarianId;
    command.ExecuteNonQuery();
}
```

Procedura `returneaza` nu întoarce penalitatea calculată. `Return` o citește după apel, pe aceeași conexiune: întâi află cheia împrumutului cu **`ExecuteScalar()`** (prima coloană din prima linie a rezultatului, sau `null` dacă nu există linii), apoi apelează procedura, apoi citește zilele de întârziere și suma din `penalitati`:

```csharp
object? value = find.ExecuteScalar();   // prima coloana din prima linie, sau null
if (value is not null) loanId = Convert.ToInt32(value);
...
using (OracleCommand command = Procedure(connection, "pkg_biblioteca.returneaza"))
{
    command.Parameters.Add("p_cod_inventar", OracleDbType.Varchar2).Value = code;
    command.ExecuteNonQuery();
}
...
return new ReturnResult(code, Math.Max(0, reader.GetInt("zile")), reader.GetNullableDecimal("suma"));
```

> [!NOTE]
> **Tranzacții**
>
> Pachetul nu face `COMMIT`: confirmarea este treaba clientului. Comanda noastră rulează fără tranzacție explicită, deci ODP.NET o confirmă automat după apel (secțiunea 6.6). Toate instrucțiunile din procedură (de exemplu `UPDATE imprumuturi` și `INSERT INTO penalitati`) se confirmă împreună.

### Rezultat

În testul `Lend_Extend_Return_RoundTrip`, exemplarul BIB-0007 („Enigma Otiliei”) este împrumutat lui Zaharia Paul (Student): scadența este peste 14 zile, după prelungire peste 21, iar returnarea la timp nu are penalitate. În testul `Return_Late_RecordsThePenalty`, returnarea cărții „Dune” (BIB-0030), restantă de 26 de zile, înregistrează o penalitate de 26 × 0,50 = 13,00 lei, iar fereastra ar afișa „BIB-0030 a fost returnat cu 26 de zile întârziere: penalitate 13,00 lei.” Zilele depind de data rulării, pentru că datele de test sunt calculate față de ziua creării bazei.

## 7.5 Apelul unei funcții

### Teorie

O funcție întoarce o valoare. În ADO.NET, valoarea întoarsă este un parametru cu direcția **`ParameterDirection.ReturnValue`**. Pentru texte trebuie dată și dimensiunea maximă (`Size`), ca driverul să rezerve spațiu pentru rezultat.

### În proiect

```csharp
public string CanBorrow(int readerId)
{
    using OracleConnection connection = database.Open();
    using OracleCommand command = connection.CreateCommand();
    command.CommandType = CommandType.StoredProcedure;   // CommandText este numele subprogramului
    command.CommandText = "pkg_biblioteca.poate_imprumuta";
    command.BindByName = true;

    // valoarea intoarsa de o functie este un parametru cu directia ReturnValue
    OracleParameter result = command.Parameters.Add("rezultat", OracleDbType.Varchar2, 200);
    result.Direction = ParameterDirection.ReturnValue;
    command.Parameters.Add("p_pk_cititor", OracleDbType.Int32).Value = readerId;

    command.ExecuteNonQuery();
    return result.Value.ToString()!;
}
```

Funcția se putea apela și dintr-o interogare: `SELECT pkg_biblioteca.poate_imprumuta(:id) FROM dual`, cu `ExecuteScalar()`.

### Rezultat

| Cititor | `CanBorrow` |
| --- | --- |
| Zaharia Paul (15) | `DA` |
| Nistor Diana (16) | `cititor inactiv` |
| Rusu Alexandru (3) | `are penalități neplătite` |

## 7.6 Erorile aplicației: RAISE_APPLICATION_ERROR

### Teorie

Când o regulă nu este respectată, pachetul ridică o eroare cu `RAISE_APPLICATION_ERROR(-20205, 'Împrumut refuzat: ...')`. Codurile -20000...-20999 sunt rezervate pentru erorile aplicațiilor, iar mesajul este scris de programator, pentru utilizator. În C#, eroarea ajunge ca `OracleException` cu `Number = 20205`.

Mesajul complet al excepției conține însă și **stiva de apeluri** PL/SQL (liniile `ORA-06512`) și o adresă de documentație, utile programatorului, nu bibliotecarului.

### În proiect

`DatabaseErrors.Describe` recunoaște erorile aplicației și păstrează doar textul din PL/SQL (`src/ELibrary.Data/DatabaseErrors.cs`):

```csharp
public static bool IsApplicationError(Exception ex) => OracleCode(ex) is >= 20000 and <= 20999;

public static string Describe(Exception ex)
{
    // ORA-20205: Împrumut refuzat: cititor inactiv.\nORA-06512: at "BIB_6403_1.PKG_BIBLIOTECA", line 30 ...
    // pastram doar textul din PL/SQL, fara cod si fara stiva de apeluri (ORA-06512)
    if (IsApplicationError(ex))
    {
        string first = Innermost(ex).Message.Split('\n')[0];
        return Regex.Replace(first, @"^ORA-\d{5}:\s*", "").Trim();
    }
    ...
}
```

### Rezultat

Mesajul real al excepției, pentru un împrumut cerut de Rusu Alexandru:

```
Number: 20205
Message:
ORA-20205: Împrumut refuzat: are penalități neplătite.
ORA-06512: at "BIB_6403_1.PKG_BIBLIOTECA", line 93
ORA-06512: at line 1
https://docs.oracle.com/error-help/db/ora-20205/
Describe: Împrumut refuzat: are penalități neplătite.
```

Linia `ORA-06512: at line 1` arată blocul anonim prin care ODP.NET a apelat procedura (secțiunea 7.4). Testele verifică mesajele pentru fiecare refuz:

| Operația | Cod | Mesajul afișat |
| --- | --- | --- |
| împrumut BIB-0001 | 20204 | Exemplarul este deja împrumutat. |
| împrumut BIB-0003 | 20203 | Exemplarul nu poate fi împrumutat (stare: CASAT). |
| împrumut BIB-9999 | 20202 | Exemplarul BIB-9999 nu există. |
| împrumut pentru `nimeni@exemplu.ro` | 20201 | Nu există cititorul cu adresa nimeni@exemplu.ro. |
| împrumut pentru Nistor Diana | 20205 | Împrumut refuzat: cititor inactiv. |
| prelungire BIB-0001 („Ion”) | 20003 | Cartea este rezervată de alți cititori. |
| prelungire BIB-0030 (restant) | 20002 | Împrumutul este restant și nu mai poate fi prelungit. |
| returnare BIB-0002 | 20206 | Exemplarul BIB-0002 nu este împrumutat. |

## 7.7 Fereastra împrumuturilor și bara de mesaje

### Teorie

Un refuz al pachetului nu este o eroare a programului, ci un răspuns obișnuit, iar bibliotecarul trebuie să-l vadă fără să fie întrerupt. Pentru astfel de mesaje, o **bară de mesaje** în fereastră (verde pentru reușită, roșu pentru refuz) este mai potrivită decât o casetă `MessageBox`, care trebuie închisă de fiecare dată. Casetele rămân pentru întrebări (confirmarea unei ștergeri) și pentru erorile neașteptate.

### În proiect

`LoansForm` (`src/ELibrary.App/LoansForm.cs`) apelează depozitul și scrie rezultatul în `messageLabel`:

```csharp
private void extendButton_Click(object sender, EventArgs e)
{
    if (Selected is not CurrentLoan loan) return;
    try
    {
        DateTime due = _loans.Extend(loan.InventoryCode, 7);
        LoadLoans(loan.InventoryCode);
        ShowMessage($"Scadența pentru {loan.InventoryCode} a fost prelungită până la {due:dd.MM.yyyy}.", error: false);
    }
    catch (Exception ex)
    {
        // de exemplu ORA-20003: cartea este rezervata de alti cititori
        ShowMessage(DatabaseErrors.Describe(ex), error: true);
    }
}
```

Textele rezumatului și ale returnării sunt în `ELibrary.Core` (`LoanTexts`), testate unitar ca în Lucrarea 5: „13 împrumuturi în curs, dintre care 6 restante”, „BIB-0007 a fost returnat la timp.”

Meniul **Împrumuturi → Împrumuturi în curs...** (**Ctrl+I**) deschide fereastra.

### Rezultat

Prelungirea împrumutului lui Popescu Andrei („Ion”) este refuzată: cartea are o rezervare activă, a lui Ciobanu Radu. Mesajul apare în bara de jos (captura din secțiunea 7.3).

## 7.8 Formularul de împrumut

### Teorie

Formularul poate întreba baza **înainte** de împrumut dacă cititorul poate împrumuta (funcția `poate_imprumuta`) și poate afișa răspunsul. Acesta este doar un ajutor: între întrebare și împrumut situația se poate schimba (alt bibliotecar împrumută cititorului o carte). Decizia finală o ia procedura `imprumuta`, care verifică din nou totul, în tranzacția împrumutului.

Tabela `imprumuturi` reține și bibliotecarul care a făcut împrumutul. Până la autentificare (Lucrarea 12), aplicația folosește un bibliotecar fix, păstrat în `AppSession`.

### În proiect

`LendForm` (`src/ELibrary.App/LendForm.cs`) are codul exemplarului (`CharacterCasing = Upper`, deci „bib-0007” devine „BIB-0007” la scriere) și lista cititorilor. Pachetul caută cititorul după e-mail, deci cititorii fără e-mail (Ilie Raluca) nu apar în listă:

```csharp
readerComboBox.DataSource = _readers.Search(null, includeInactive: true)
    .Where(r => r.Email is not null).ToList();
...
private void readerComboBox_SelectionChangeCommitted(object sender, EventArgs e)
{
    if (readerComboBox.SelectedItem is not ReaderRow reader) return;
    string answer = _loans.CanBorrow(reader.Id);
    bool ok = answer == "DA";
    statusLabel.Text = ok ? "Poate împrumuta." : "Nu poate împrumuta: " + answer + ".";
    statusLabel.ForeColor = ok ? Color.ForestGreen : Color.Firebrick;
}
...
_loans.Lend(codeTextBox.Text, reader.Email!, AppSession.LibrarianId);
DialogResult = DialogResult.OK;
```

### Rezultat

Pentru Zaharia Paul, formularul arată „Poate împrumuta.”:

![Împrumut nou](img/07-imprumut-nou.png)

Pentru Rusu Alexandru, răspunsul funcției este negativ; dacă bibliotecarul apasă totuși **Împrumută**, procedura refuză împrumutul:

![Împrumut refuzat de pachet](img/07-imprumut-refuzat.png)

## 7.9 Teste care refac datele

### Teorie

Un împrumut sau o returnare lasă urme: o linie nouă în `imprumuturi`, o penalitate în `penalitati`. Ca testele să poată rula de oricâte ori, fiecare test care modifică date le reface la final, în `finally`. Pentru asta, testele au voie să folosească SQL direct: ele verifică depozitul, nu sunt parte din aplicație.

Erorile se testează cu o **teorie** (`[DbTheory]`): același test, cu mai multe seturi de date, câte unul pentru fiecare refuz.

### În proiect

`TestDatabase.Execute` rulează o comandă pe baza de test (`tests/ELibrary.Tests/TestDatabase.cs`). Testul returnării cu întârziere reface împrumutul (`tests/ELibrary.Tests/Data/LoanRepositoryTests.cs`):

```csharp
[DbFact]
public void Return_Late_RecordsThePenalty()
{
    // Dune (BIB-0030), imprumutata de Rusu Alexandru, este cea mai restanta carte
    CurrentLoan loan = Assert.Single(_loans.GetCurrentLoans("BIB-0030"));
    try
    {
        ReturnResult result = _loans.Return("BIB-0030");

        Assert.Equal(loan.DaysOverdue, result.DaysLate);
        Assert.Equal(loan.DaysOverdue * 0.50m, result.Penalty);   // Student: 0,50 lei pe zi
    }
    finally
    {
        // refacem imprumutul: fara penalitatea noua si fara data returnarii
        TestDatabase.Execute("DELETE FROM penalitati WHERE pk_imprumut = :id AND data_plata IS NULL AND data_emitere = TRUNC(SYSDATE)",
            ("id", loan.LoanId));
        TestDatabase.Execute("UPDATE imprumuturi SET data_returnare = NULL WHERE pk_imprumut = :id", ("id", loan.LoanId));
    }
    Assert.Single(_loans.GetCurrentLoans("BIB-0030"));
}

[DbTheory]
[InlineData("BIB-0001", Zaharia, 20204, "Exemplarul este deja împrumutat.")]
[InlineData("BIB-0003", Zaharia, 20203, "Exemplarul nu poate fi împrumutat (stare: CASAT).")]
...
public void Lend_Refused_ShowsThePackageMessage(string code, string email, int oraCode, string message)
{
    var ex = Assert.Throws<OracleException>(() => _loans.Lend(code, email, Librarian));

    Assert.Equal(oraCode, ex.Number);
    Assert.True(DatabaseErrors.IsApplicationError(ex));
    Assert.Equal(message, DatabaseErrors.Describe(ex));
}
```

### Rezultat

```
Test run summary: Passed!
  total: 139
  failed: 0
  succeeded: 139
  skipped: 0
```

## 7.10 Capcane frecvente

> [!WARNING]
> **Atenție**
>
> - **Numele parametrilor diferă de cele din PL/SQL** (`email` în loc de `p_email`): `ORA-06550` cu `PLS-00306: wrong number or types of arguments in call to 'IMPRUMUTA'`.
> - **`BindByName` uitat**: parametrii se leagă în ordinea adăugării, care trebuie să fie exact ordinea din procedură.
> - **Funcție apelată fără parametrul `ReturnValue`**: `PLS-00221: 'POATE_IMPRUMUTA' is not a procedure or is undefined` (Oracle o caută ca procedură). **Fără `Size`** pentru un rezultat text: `ORA-06502: PL/SQL: numeric or value error: character string buffer too small`.
> - **Mesajul complet afișat utilizatorului**: liniile `ORA-06512` și adresa de documentație nu-l ajută pe bibliotecar.
> - **Regulile copiate în C#** („dacă exemplarul este casat, nu-l împrumuta”): la prima schimbare a regulii în pachet, cele două variante nu mai coincid.
> - **`COMMIT` în pachet**: ar confirma și modificările făcute de client înainte de apel. Lăsați confirmarea în seama clientului.

## 7.11 Testează

1. Rulați testele: `powershell -ExecutionPolicy Bypass -File tests/ruleaza.ps1` (139 de teste).
2. În aplicație, împrumutați exemplarul BIB-0007 lui Zaharia Paul, prelungiți împrumutul și returnați exemplarul. Urmăriți linia din tabela `imprumuturi` în SQL Developer după fiecare pas.
3. Returnați „Dune” (BIB-0030): ce penalitate apare? Căutați-o în tabela `penalitati`.
4. Schimbați temporar numele parametrului `p_email` în `email` și rulați testele: ce eroare primiți? Apoi ștergeți dimensiunea (`200`) a parametrului `rezultat` din `CanBorrow`.

## 7.12 Lucrează singur

Pornind de la `etapa-07`, adăugați în catalog butonul **Carte nouă**: un formular cu titlul, editura, domeniul, anul, limba, autorii (aleși dintr-o listă, în ordine) și numărul de exemplare. Salvarea scrie în `carti`, `carti_autori` și `exemplare`, iar dacă o comandă eșuează, nu trebuie să rămână nimic în baza de date. Verificați cu testele din `etapa-08`.

## 7.13 Verificați-vă înțelegerea

> [!NOTE]
> **Verificați-vă înțelegerea**
>
> 1. De ce formularul de împrumut afișează răspunsul funcției `poate_imprumuta`, dar nu se bazează pe el?
> 2. Ce înseamnă `ORA-06512` în mesajul unei erori?
> 3. Ce întoarce `ExecuteScalar()` pentru o interogare fără linii?
> 4. De ce testele pot folosi `DELETE` direct, dar aplicația nu?

<details>
<summary>Răspunsuri</summary>

**1.** Între afișare și împrumut situația cititorului se poate schimba. Doar procedura `imprumuta` verifică regulile în aceeași tranzacție cu împrumutul, cu exemplarul blocat.

**2.** Este o linie din stiva de apeluri PL/SQL: arată unde a apărut eroarea (pachetul și linia). Este utilă la depanare, nu utilizatorului.

**3.** `null`.

**4.** Testele refac datele de test, pe baza de test. Aplicația lucrează cu date reale și trebuie să respecte regulile din pachet (de exemplu, istoricul împrumuturilor nu se șterge).

</details>

## 7.14 Ce s-a schimbat

```powershell
git diff --stat etapa-06 etapa-07
```

Etapa adaugă:
- în `ELibrary.Core`: `CurrentLoan`, `ReturnResult` și textele `LoanTexts`;
- în `ELibrary.Data`: depozitul `LoanRepository` și traducerea erorilor `ORA-20xxx` în `DatabaseErrors`;
- în `ELibrary.App`: ferestrele `LoansForm` și `LendForm`, meniul **Împrumuturi** și `AppSession`;
- testele `LoanTextsTests`, `LoanRepositoryTests` și metoda `TestDatabase.Execute`.
