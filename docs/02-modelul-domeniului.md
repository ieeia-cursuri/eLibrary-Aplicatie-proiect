# Lucrarea 2. Modelul domeniului în C#: clase, validare, teste unitare

> [!IMPORTANT]
> **Obiectivele lucrării**
>
> - descrieți entitățile bibliotecii prin clase C#: carte, autor, exemplar, cititor, împrumut;
> - folosiți proprietăți calculate, tipuri care acceptă `null`, enumerări și metode de extensie;
> - scrieți reguli de validare independente de interfață;
> - verificați modelul cu teste unitare: tiparul Arrange–Act–Assert, teorii, testul care eșuează.

## 2.1 Obiectivul etapei

Adăugăm proiectul **`ELibrary.Core`**, modelul domeniului: clasele care descriu lumea bibliotecii și regulile lor simple (o carte are exemplare, un exemplar deteriorat nu se împrumută, un împrumut în curs poate fi restant, un cititor are nume și o adresă de e-mail validă). Modelul nu depinde de ferestre și nici de baza de date, deci îl putem verifica în întregime cu teste unitare.

## 2.2 Ce trebuie să știi dinainte

> [!NOTE]
> **Înainte de a începe**
>
> Porniți de la `etapa-01`. Recitiți în [Anexa A](anexa-a-baza-de-date.md) tabelele `carti`, `autori`, `exemplare`, `cititori` și `imprumuturi`: clasele din această lucrare le corespund, coloană cu coloană.

Din Lucrarea 1 folosim soluția, proiectul de teste și atributele `[Fact]`/`[Theory]` (secțiunea 1.7).

## 2.3 Clase și proprietăți

### Teorie

O **clasă** descrie un tip de obiecte: datele lor (câmpuri, proprietăți) și comportamentul lor (metode). O **proprietate** arată ca un câmp, dar are două metode ascunse, `get` și `set`. Câteva forme pe care le folosim:

- **proprietatea automată** `public int Year { get; set; }`: compilatorul generează câmpul în care se păstrează valoarea;
- **proprietatea calculată** `public string FullName => ...;`: nu păstrează nimic, își calculează valoarea la fiecare citire;
- **membrul obligatoriu** `required`: obiectul nu se poate crea fără să-i dăm valoare (`new Book { Title = "Ion" }`);
- **tipurile care acceptă `null`**: `int?`, `DateTime?`, `string?` (o coloană Oracle fără `NOT NULL`).

**C# 14** adaugă cuvântul cheie **`field`**: în interiorul unei proprietăți, înseamnă câmpul generat de compilator. Putem astfel adăuga o regulă în `set` fără să declarăm separat un câmp.

### În proiect

Fiecare tabelă importantă are o clasă în `src/ELibrary.Core/Models/`. Numele claselor și ale proprietăților sunt în engleză (`Book`, `Reader`), comentariile în română, iar tipurile urmează coloanele (`NUMBER(4)` fără `NOT NULL` → `int?`). Cartea, din [src/ELibrary.Core/Models/Book.cs](../src/ELibrary.Core/Models/Book.cs):

```csharp
public class Book
{
    public int Id { get; set; }
    public string? Isbn { get; set; }

    /// <summary>
    /// Titlul, fara spatii la inceput si la sfarsit. Cuvantul cheie "field" (C# 14)
    /// inseamna campul generat de compilator pentru proprietate.
    /// </summary>
    public required string Title
    {
        get;
        set => field = value.Trim();
    }

    public int? PublisherId { get; set; }
    public int DomainId { get; set; }
    public int? Year { get; set; }
    public int? Pages { get; set; }
    public string Language { get; set; } = "română";

    /// <summary>Autorii, in ordinea de pe coperta (carti_autori.ordine).</summary>
    public List<Author> Authors { get; } = [];

    /// <summary>Exemplarele cartii.</summary>
    public List<Copy> Copies { get; } = [];

    // ...
    public override string ToString() => Year is null ? Title : $"{Title} ({Year})";
}
```

`= "română"` este valoarea implicită, ca `DEFAULT 'română'` din tabelă. `[]` este o **expresie de colecție**: o listă goală. `ToString()` dă textul afișat când obiectul apare într-o listă sau într-un mesaj. Împrumutul, din [src/ELibrary.Core/Models/Loan.cs](../src/ELibrary.Core/Models/Loan.cs), are o proprietate și o metodă calculate:

```csharp
/// <summary>Imprumutul este in curs (exemplarul nu a fost returnat).</summary>
public bool IsOpen => ReturnDate is null;

/// <summary>
/// Zilele de intarziere la data data: pentru un imprumut in curs, fata de "azi";
/// pentru unul incheiat, fata de data returnarii. Niciodata negative.
/// </summary>
public int DaysOverdue(DateTime today)
{
    DateTime end = (ReturnDate ?? today).Date;
    return Math.Max(0, (end - DueDate.Date).Days);
}
```

`DaysOverdue` primește data de azi ca parametru, în loc să citească `DateTime.Today`. Astfel rezultatul depinde doar de datele primite, iar testul poate alege orice „azi”. Operatorul `??` dă valoarea din dreapta când cea din stânga este `null`. `.Date` păstrează doar ziua (ora devine 00:00), ca `TRUNC` din Oracle.

### Rezultat

```csharp
var book = new Book { Title = "  Ion  ", Year = 1920 };
Console.WriteLine(book);                // Ion (1920)
var b2 = new Book();                    // eroare de compilare CS9035: Title este required
```

Comportamentul exact este verificat de testele din secțiunea 2.7.

## 2.4 Enumerări și metode de extensie

### Teorie

O **enumerare** (`enum`) este un tip cu un set fix de valori cu nume. Este mai sigură decât un șir de caractere: compilatorul respinge o valoare greșită, iar editorul le propune pe cele corecte.

O **metodă de extensie** este o metodă statică dintr-o clasă statică, al cărei prim parametru are cuvântul `this`. Ea se apelează ca și cum ar aparține tipului extins: `state.IsLendable()`. Așa adăugăm comportament unei enumerări, care nu poate avea metode proprii.

O **expresie `switch`** (`valoare switch { caz => rezultat, ... }`) alege un rezultat după valoare, iar **tiparul** `is A or B or C` verifică mai multe valori deodată.

### În proiect

Starea unui exemplar este, în baza de date, un text verificat de constrângerea `ck_exemplare_stare`. În C# devine o enumerare, iar conversia în ambele sensuri stă într-un singur loc, [src/ELibrary.Core/Models/CopyState.cs](../src/ELibrary.Core/Models/CopyState.cs):

```csharp
public enum CopyState
{
    New,        // NOU
    Good,       // BUN
    Worn,       // UZAT
    Damaged,    // DETERIORAT
    Lost,       // PIERDUT
    Discarded   // CASAT
}

public static class CopyStates
{
    private static readonly Dictionary<CopyState, string> Codes = new()
    {
        [CopyState.New] = "NOU",
        [CopyState.Good] = "BUN",
        // ...
    };

    /// <summary>Codul din baza de date (NOU, BUN...).</summary>
    public static string ToCode(this CopyState state) => Codes[state];

    /// <summary>
    /// Exemplarele deteriorate, pierdute sau casate nu se pot imprumuta
    /// (aceeasi regula ca in trg_imprumuturi_bi si pkg_biblioteca).
    /// </summary>
    public static bool IsLendable(this CopyState state) =>
        state is CopyState.New or CopyState.Good or CopyState.Worn;
}
```

`IsLendable` repetă o regulă din baza de date doar pentru **afișare** (de exemplu, numărul de exemplare disponibile). Decizia finală la împrumut rămâne a pachetului `pkg_biblioteca` (secțiunea 0.6).

### Rezultat

```csharp
CopyStates.FromCode("DETERIORAT")       // CopyState.Damaged
CopyState.Worn.ToCode()                 // "UZAT"
CopyState.Lost.IsLendable()             // false
CopyState.Damaged.DisplayName()         // "deteriorat"
```

## 2.5 Colecții și LINQ

### Teorie

`List<T>` este o listă care își mărește singură capacitatea. **LINQ** (*Language Integrated Query*) adaugă colecțiilor metode de interogare asemănătoare cu SQL: `Where` (filtrare), `Select` (proiecție), `Count`, `Any`, `OrderBy`... Ele primesc **expresii lambda**, adică funcții scurte scrise pe loc: `c => c.IsOnLoan` înseamnă „pentru fiecare `c`, întoarce `c.IsOnLoan`”.

### În proiect

Două proprietăți calculate ale cărții:

```csharp
/// <summary>Autorii, separati prin virgula: "Abraham Silberschatz, Henry F. Korth".</summary>
public string AuthorNames => string.Join(", ", Authors.Select(a => a.FullName));

/// <summary>Cate exemplare se pot imprumuta (starea le permite si nu sunt imprumutate).</summary>
public int AvailableCopies => Copies.Count(c => c.State.IsLendable() && !c.IsOnLoan);
```

Prima face în C# ce face `LISTAGG` în vederea `v_catalog`, iar a doua ce face coloana `disponibile` din aceeași vedere. Când lucrăm cu baza de date, vom lăsa calculul în SQL (Lucrarea 4), pentru că baza le face pentru toate cărțile deodată, fără să aducă toate exemplarele în aplicație.

### Rezultat

Pentru o carte cu patru exemplare (unul împrumutat, unul deteriorat, două libere), `AvailableCopies` este 2. Este testul `AvailableCopies_CountsOnlyLendableCopiesNotOnLoan` din secțiunea 2.7.

## 2.6 Validarea datelor în model

### Teorie

**Validarea** verifică datele introduse de utilizator înainte de a le salva. Baza de date are deja constrângeri (`NOT NULL`, `CHECK`, `UNIQUE`), dar mesajele ei sunt tehnice (`ORA-01400: cannot insert NULL...`) și apar doar după ce trimitem comanda. Validarea din aplicație dă mesaje clare, pentru toate câmpurile deodată, înainte de salvare. Constrângerile din baza de date rămân: ele sunt ultima linie de apărare.

Validarea stă în **model**, nu în fereastră: aceeași regulă poate fi folosită de mai multe ferestre și poate fi testată fără interfață.

O **expresie regulată** (*regex*) descrie forma unui text. De exemplu, `^[^@\s]+@[^@\s]+\.[^@\s]+$` înseamnă: cel puțin un caracter care nu este `@` sau spațiu, apoi `@`, apoi un domeniu care conține un punct. Atributul `[GeneratedRegex]` face ca expresia să fie compilată o singură dată, la compilarea proiectului.

Un **`record`** este o clasă cu **egalitate după valori**: două obiecte cu aceleași proprietăți sunt egale. Este potrivit pentru obiecte mici care doar transportă date, cum este o eroare de validare.

### În proiect

[src/ELibrary.Core/Validation/ValidationError.cs](../src/ELibrary.Core/Validation/ValidationError.cs) și un fragment din [src/ELibrary.Core/Validation/ReaderValidator.cs](../src/ELibrary.Core/Validation/ReaderValidator.cs):

```csharp
public record ValidationError(string Field, string Message);
```

```csharp
public static partial class ReaderValidator
{
    // expresie regulata generata la compilare (atributul GeneratedRegex)
    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailPattern();

    public static IReadOnlyList<ValidationError> Validate(Reader reader, DateTime today)
    {
        var errors = new List<ValidationError>();

        if (string.IsNullOrWhiteSpace(reader.LastName))
            errors.Add(new(nameof(Reader.LastName), "Numele este obligatoriu."));
        else if (reader.LastName.Trim().Length > 50)
            errors.Add(new(nameof(Reader.LastName), "Numele are cel mult 50 de caractere."));

        // ... prenumele, la fel

        if (!string.IsNullOrWhiteSpace(reader.Email))
        {
            string email = reader.Email.Trim();
            if (email.Length > 100)
                errors.Add(new(nameof(Reader.Email), "Adresa de e-mail are cel mult 100 de caractere."));
            else if (!EmailPattern().IsMatch(email))
                errors.Add(new(nameof(Reader.Email), "Adresa de e-mail nu are forma nume@domeniu.ro."));
        }

        // ... telefonul, data nasterii (nu in viitor), categoria (obligatorie)
        return errors;
    }
}
```

Limitele (50, 100 de caractere) sunt cele din tabela `cititori`. `nameof(Reader.Email)` dă textul `"Email"`, dar verificat de compilator: dacă redenumim proprietatea, se schimbă și el. În Lucrarea 6, fereastra de editare va folosi câmpul `Field` ca să afișeze mesajul lângă controlul corespunzător.

### Rezultat

Pentru un cititor cu numele și prenumele goale, `Validate` întoarce două erori:

```text
ValidationError { Field = LastName, Message = Numele este obligatoriu. }
ValidationError { Field = FirstName, Message = Prenumele este obligatoriu. }
```

(Așa afișează un `record` metoda `ToString()`, generată automat.)

## 2.7 Teste unitare

### Teorie

Un **test unitar** verifică o singură unitate de cod (o metodă, o clasă), izolată de restul sistemului: fără bază de date, fără fișiere, fără ceas. De aceea rulează în milisecunde și dă mereu același rezultat. Un test bine scris are trei părți, tiparul **Arrange–Act–Assert**:

1. **Arrange** – pregătim datele (un cititor corect, apoi îl „stricăm” într-un singur loc);
2. **Act** – apelăm codul testat;
3. **Assert** – verificăm rezultatul.

Un test este util doar dacă poate **eșua**: înainte să ne bazăm pe el, merită să vedem că prinde o greșeală.

### În proiect

Testele modelului sunt în `tests/ELibrary.Tests/Core/`. Proiectul de teste are acum o referință la `ELibrary.Core`:

```powershell
dotnet add tests/ELibrary.Tests reference src/ELibrary.Core
```

Un fragment din [tests/ELibrary.Tests/Core/ReaderValidatorTests.cs](../tests/ELibrary.Tests/Core/ReaderValidatorTests.cs):

```csharp
private static readonly DateTime Today = new(2026, 12, 10);

// un cititor corect, pe care fiecare test il "strica" intr-un singur loc
private static Reader ValidReader() => new()
{
    LastName = "Popescu",
    FirstName = "Andrei",
    Email = "andrei.popescu@exemplu.ro",
    Phone = "0722 111 222",
    BirthDate = new DateTime(2004, 5, 17),
    CategoryId = 1
};

[Fact]
public void EmptyNames_AreRejected()
{
    // Arrange
    var reader = ValidReader();
    reader.LastName = "  ";
    reader.FirstName = "";

    // Act
    var errors = ReaderValidator.Validate(reader, Today);

    // Assert
    Assert.Equal(
        [new ValidationError("LastName", "Numele este obligatoriu."),
         new ValidationError("FirstName", "Prenumele este obligatoriu.")],
        errors);
}

[Theory]
[InlineData("ana@exemplu.ro", true)]
[InlineData("ana.maria@student.tuiasi.ro", true)]
[InlineData("ana@exemplu", false)]
[InlineData("ana exemplu.ro", false)]
[InlineData("@exemplu.ro", false)]
[InlineData("ana@@exemplu.ro", false)]
public void Email_MustLookLikeAnAddress(string email, bool valid)
{
    var reader = ValidReader();
    reader.Email = email;

    var errors = ReaderValidator.Validate(reader, Today);

    Assert.Equal(valid, !errors.Any(e => e.Field == nameof(Reader.Email)));
}
```

`Assert.Equal` compară cele două liste element cu element, iar elementele (de tip `record`) după valori. Celelalte fișiere de teste: [CopyStateTests.cs](../tests/ELibrary.Tests/Core/CopyStateTests.cs), [BookTests.cs](../tests/ELibrary.Tests/Core/BookTests.cs), [LoanTests.cs](../tests/ELibrary.Tests/Core/LoanTests.cs). Testul de structură `Core_DependsOnNothing` verifică dacă `ELibrary.Core` a rămas fără dependențe.

### Rezultat

Toate testele trec:

```text
Test run summary: Passed!
  total: 52
  failed: 0
  succeeded: 52
  skipped: 0
  duration: 1s 784ms
```

Am verificat și că testele prind o greșeală: am înlocuit, temporar, expresia pentru e-mail cu una prea permisivă, `^.+@.+$`. Două cazuri din teorie au eșuat, cu mesaje care arată exact intrarea problematică:

```text
failed ELibrary.Tests.Core.ReaderValidatorTests.Email_MustLookLikeAnAddress(email: "ana@exemplu", valid: False) (4ms)
  Assert.Equal() Failure: Values differ
  Expected: False
  Actual:   True
    at ELibrary.Tests.Core.ReaderValidatorTests.Email_MustLookLikeAnAddress(String email, Boolean valid) in ...\ReaderValidatorTests.cs:57
failed ELibrary.Tests.Core.ReaderValidatorTests.Email_MustLookLikeAnAddress(email: "ana@@exemplu.ro", valid: False) (0ms)
  ...
Test run summary: Failed!
  total: 52
  failed: 2
  succeeded: 50
```

## 2.8 Capcane frecvente

> [!WARNING]
> **Atenție**
>
> - **`DateTime.Today` în interiorul modelului**: testele ar depinde de ziua în care rulează. Primiți data ca parametru.
> - **Compararea datelor cu oră**: `DueDate` citită din Oracle poate avea și oră. Folosiți `.Date` înainte de a număra zile.
> - **Șiruri „magice” pentru stări** (`if (stare == "Bun")`): o greșeală de literă nu este prinsă de compilator. Folosiți enumerarea și convertiți textul într-un singur loc.
> - **Validarea doar în fereastră**: regula nu mai poate fi testată și trebuie copiată în fiecare fereastră nouă.
> - **Un test care verifică prea multe deodată**: când eșuează, nu știți ce s-a stricat. Un test, o idee.

## 2.9 Testează

1. Compilați soluția și rulați testele:

   ```powershell
   dotnet test --solution ELibrary.slnx
   ```

2. Faceți voi un test să eșueze (de exemplu, schimbați `Math.Max(0, ...)` din `DaysOverdue`), citiți mesajul, apoi refaceți codul.
3. Toate testele proiectului: `powershell -ExecutionPolicy Bypass -File tests/ruleaza.ps1`.

## 2.10 Lucrează singur

Pornind de la `etapa-02`, adăugați proiectul `src/ELibrary.Data` (bibliotecă `net10.0`), cu pachetul NuGet **Oracle.ManagedDataAccess.Core** (ODP.NET) și o clasă care deschide o conexiune la baza aplicației. Șirul de conexiune se citește dintr-un fișier `appsettings.json`. În aplicație, adăugați fereastra **Ajutor → Despre conexiune**, care afișează versiunea serverului Oracle, utilizatorul conectat și numărul de cărți din catalog. Verificați cu testele din `etapa-03`.

## 2.11 Verificați-vă înțelegerea

> [!NOTE]
> **Verificați-vă înțelegerea**
>
> 1. De ce `Year` este `int?`, iar `DomainId` este `int`?
> 2. Ce avantaj are `required` față de un constructor cu parametri?
> 3. De ce metoda `DaysOverdue` primește data de azi ca parametru?
> 4. Dacă baza de date are deja constrângeri, de ce mai validăm în aplicație?

<details>
<summary>Răspunsuri</summary>

**1.** Coloana `an_aparitie` acceptă `NULL` (anul poate lipsi), iar `pk_domeniu` este `NOT NULL`: orice carte are un domeniu.

**2.** Obiectul se creează tot cu sintaxa de inițializare (`new Book { Title = ..., Year = ... }`), cu proprietățile numite, iar compilatorul refuză crearea fără membrii obligatorii. Nu avem nevoie de constructori cu multe argumente, ușor de încurcat.

**3.** Ca rezultatul să depindă doar de date. Testele aleg „azi” și dau același rezultat în orice zi.

**4.** Pentru mesaje clare, toate odată, înainte de a trimite comanda la server. Constrângerile rămân ca ultimă apărare: ele protejează baza de orice program, inclusiv de unul cu greșeli.

</details>

## 2.12 Ce s-a schimbat

```powershell
git diff --stat etapa-01 etapa-02
```

Etapa adaugă:
- proiectul `src/ELibrary.Core`: modelele din `Models/` și validarea din `Validation/`;
- testele unitare din `tests/ELibrary.Tests/Core/`;
- testul de structură `Core_DependsOnNothing`.

Aplicația și testele au acum referință la `ELibrary.Core`. Fereastra aplicației nu se schimbă în această lucrare.
