# Lucrarea 8. Tranzacții: o carte nouă, cu autori și exemplare

> [!IMPORTANT]
> **Obiectivele lucrării**
>
> - grupați mai multe comenzi într-o tranzacție (`BeginTransaction`, `Commit`, `Rollback`);
> - verificați că o eroare la mijlocul operației nu lasă date pe jumătate scrise;
> - trimiteți mai multe linii cu o singură comandă (legarea în tablou, *array binding*);
> - evitați conflictele între utilizatori la numerotarea codurilor de inventar;
> - construiți un formular mai complex: grupuri de controale, două liste între care se mută elemente, câmpuri numerice.

## 8.1 Obiectivul etapei

În catalog apare butonul **Carte nouă...**. Bibliotecarul completează datele cărții, alege autorii în ordinea de pe copertă și spune câte exemplare a cumpărat. La salvare, aplicația scrie o linie în `carti`, câte o linie pentru fiecare autor în `carti_autori` și câte o linie pentru fiecare exemplar în `exemplare`, cu coduri de inventar noi. Cele trei tabele se modifică împreună sau deloc.

## 8.2 Ce trebuie să știi dinainte

> [!NOTE]
> **Înainte de a începe**
>
> Porniți de la `etapa-07`. Recitiți `RETURNING ... INTO` și *autocommit* (secțiunea 6.6), formularele de editare cu `ErrorProvider` (secțiunile 6.4–6.5). Din eLibrary DB: tranzacțiile, `COMMIT` și `ROLLBACK`, blocările (Lucrarea 9).

Tabela `carti_autori` leagă cărțile de autori (relație mulți-la-mulți), iar coloana `ordine` păstrează ordinea autorilor. Codurile de inventar existente sunt `BIB-0001`...`BIB-0056`.

## 8.3 Tranzacția: totul sau nimic

### Teorie

O **tranzacție** este un grup de comenzi pe care baza de date le tratează ca pe o singură operație. Proprietățile ei se rezumă prin acronimul **ACID**:

- **Atomicitate**: se execută toate comenzile sau niciuna;
- **Consistență**: după tranzacție, datele respectă toate constrângerile;
- **Izolare**: ceilalți utilizatori nu văd modificările până la confirmare;
- **Durabilitate**: o tranzacție confirmată rămâne, chiar dacă serverul se oprește.

În ADO.NET, tranzacția se deschide pe conexiune cu `BeginTransaction()`, se confirmă cu `Commit()` și se anulează cu `Rollback()`. Toate comenzile executate pe acea conexiune până la confirmare fac parte din tranzacție.

Fără tranzacție, fiecare comandă se confirmă imediat (*autocommit*, secțiunea 6.6). Dacă al doilea `INSERT` eșuează, primul rămâne: în catalog ar apărea o carte fără autori și fără exemplare.

### În proiect

`BookRepository.Add` (`src/ELibrary.Data/BookRepository.cs`) scrie cele trei tabele într-o tranzacție. Dacă una dintre comenzi aruncă o excepție, blocul `catch` anulează tot și transmite excepția mai departe:

```csharp
public NewBookResult Add(NewBook book)
{
    using OracleConnection connection = database.Open();
    using OracleTransaction transaction = connection.BeginTransaction();
    try
    {
        int bookId = InsertBook(connection, book);
        InsertAuthors(connection, bookId, book.AuthorIds);
        IReadOnlyList<string> codes = InsertCopies(connection, bookId, book);

        transaction.Commit();      // abia acum modificarile devin vizibile pentru ceilalti
        return new NewBookResult(bookId, codes);
    }
    catch
    {
        transaction.Rollback();    // anuleaza tot ce s-a scris in aceasta tranzactie
        throw;                     // eroarea ajunge mai departe, neschimbata
    }
}
```

`throw;` fără argument păstrează excepția originală, cu stiva ei de apeluri. `throw ex;` ar pierde informația despre locul erorii.

> [!NOTE]
> **Tranzacția și comenzile în ODP.NET**
>
> În ODP.NET, comenzile create cu `connection.CreateCommand()` participă automat la tranzacția deschisă pe conexiune. În alți furnizori ADO.NET (de exemplu pentru SQL Server) trebuie setată și proprietatea `command.Transaction`.

### Rezultat

Testul `Add_MissingAuthor_RollsBackEverything` alege ca al doilea autor cheia 999, care nu există. Cartea se scrie în `carti`, primul autor se acceptă, dar al doilea dă eroare de cheie străină. După `Rollback`, cartea nu apare în catalog:

```csharp
var ex = Assert.Throws<OracleException>(() => _books.Add(Book(title, 29, 999)));

Assert.Equal(24381, ex.Number);                       // ORA-24381: error(s) in array DML
Assert.Equal(2291, DatabaseErrors.OracleCode(ex));     // eroarea liniei 2 din tablou
Assert.Equal("Unul dintre autorii aleși nu există.", DatabaseErrors.Describe(ex));
Assert.Equal(0, CountTitle(title));   // ROLLBACK: nici cartea nu a ramas
```

Codul 24381 este explicat în secțiunea următoare.

## 8.4 Legarea în tablou (array binding)

### Teorie

Pentru trei exemplare am putea executa de trei ori aceeași comandă `INSERT`, cu alți parametri. Fiecare execuție este însă un drum dus-întors până la server (*round trip*). ODP.NET permite **legarea în tablou**: fiecare parametru primește un tablou de valori, iar `ArrayBindCount` spune câte linii sunt. Comanda pleacă o singură dată, iar serverul o execută pentru fiecare linie.

Dacă o linie eșuează, Oracle raportează eroarea generală **`ORA-24381: error(s) in array DML`**. Eroarea liniei (de exemplu `ORA-02291`) se află în colecția `OracleException.Errors`, cu poziția liniei în `ArrayBindIndex`.

### În proiect

Autorii cărții, cu ordinea lor, într-o singură comandă:

```csharp
command.CommandText = "INSERT INTO carti_autori (pk_carte, pk_autor, ordine) VALUES (:pk_carte, :pk_autor, :ordine)";
command.ArrayBindCount = authorIds.Count;
command.Parameters.Add("pk_carte", OracleDbType.Int32).Value = Enumerable.Repeat(bookId, authorIds.Count).ToArray();
command.Parameters.Add("pk_autor", OracleDbType.Int32).Value = authorIds.ToArray();
command.Parameters.Add("ordine", OracleDbType.Int32).Value = Enumerable.Range(1, authorIds.Count).ToArray();
command.ExecuteNonQuery();
```

Prima variantă a testului de mai sus aștepta `ex.Number == 2291` și a eșuat: excepția avea codul 24381. Am văzut ce conține excepția cu un mic program de probă:

```
Number: 24381
Message: ORA-24381: error(s) in array DML
https://docs.oracle.com/error-help/db/ora-24381/
ORA-02291: integrity constraint (BIB_6403_1.FK_CA_AUTOR) violated - parent key not found
https://docs.oracle.com/error-help/db/ora-02291/
Errors.Count: 2
  Number=24381 ArrayBindIndex=-1 Message=ORA-24381: error(s) in array DML
  Number=2291 ArrayBindIndex=1 Message=ORA-02291: integrity constraint (BIB_6403_1.FK_CA_AUTOR) violated - parent key not found
```

De aceea, `DatabaseErrors.OracleCode` caută acum în `Errors` eroarea unei linii (`src/ELibrary.Data/DatabaseErrors.cs`):

```csharp
if (e is OracleException { Number: > 0 } oracle)
{
    // ORA-24381 ("error(s) in array DML", Lucrarea 8): codul util este al liniei care a esuat,
    // in colectia Errors (cu ArrayBindIndex = pozitia liniei in tablou)
    OracleError? row = oracle.Errors.Cast<OracleError>().FirstOrDefault(r => r.ArrayBindIndex >= 0);
    code = row?.Number ?? oracle.Number;
}
```

### Rezultat

Linia 1 din tablou (al doilea autor, `ArrayBindIndex = 1`) a încălcat cheia străină `FK_CA_AUTOR`. Mesajul pentru utilizator vine din dicționarul constrângerilor: „Unul dintre autorii aleși nu există.”

## 8.5 Coduri de inventar fără conflicte

### Teorie

Codurile noi continuă numerotarea: după `BIB-0056` urmează `BIB-0057`. Calculul „cel mai mare număr + 1” are aceeași problemă ca `MAX(pk)` (secțiunea 6.6): doi bibliotecari care salvează în același timp citesc același maxim și încearcă să folosească aceleași coduri. Constrângerea `uk_exemplare_cod` ar refuza a doua salvare, dar utilizatorul ar primi o eroare fără să fi greșit nimic.

Soluția din proiect este **blocarea tabelei** până la sfârșitul tranzacției: `LOCK TABLE exemplare IN EXCLUSIVE MODE`. Ceilalți utilizatori pot citi tabela, dar o a doua tranzacție care vrea să scrie în ea așteaptă până la `COMMIT` sau `ROLLBACK`. Atunci citește noul maxim. Blocarea durează doar cât salvarea, adică milisecunde.

O alternativă este o **secvență** Oracle (`CREATE SEQUENCE`), care dă numere unice fără blocare, dar poate lăsa goluri în numerotare (un număr luat într-o tranzacție anulată se pierde). Biblioteca preferă coduri consecutive.

### În proiect

Formatul codurilor este o regulă a aplicației, testată unitar (`src/ELibrary.Core/InventoryCodes.cs`):

```csharp
public static string Format(int number) => Prefix + number.ToString("D4", CultureInfo.InvariantCulture);

public static IReadOnlyList<string> Next(int lastNumber, int count) =>
    Enumerable.Range(lastNumber + 1, count).Select(Format).ToList();
```

Depozitul blochează tabela, citește maximul și inserează exemplarele, tot cu legare în tablou:

```csharp
lockTable.CommandText = "LOCK TABLE exemplare IN EXCLUSIVE MODE";
...
max.CommandText = """
    SELECT NVL(MAX(TO_NUMBER(SUBSTR(cod_inventar, 5))), 0)
    FROM   exemplare
    WHERE  REGEXP_LIKE(cod_inventar, '^BIB-[0-9]+$')
    """;
last = Convert.ToInt32(max.ExecuteScalar());
IReadOnlyList<string> codes = InventoryCodes.Next(last, book.CopyCount);
```

Condiția `REGEXP_LIKE` ignoră eventualele coduri cu altă formă, pentru care `TO_NUMBER` ar da eroare.

### Rezultat

Testul `Add_WritesTheBookAuthorsAndCopies` adaugă o carte cu 3 exemplare și primește codurile `BIB-0057`, `BIB-0058`, `BIB-0059`, apoi verifică în catalog autorii („Dan Popa, Mihaela Ionescu”, în ordinea aleasă) și cele 3 exemplare disponibile, cu starea „nou”.

## 8.6 Formularul cărții noi

### Teorie

Un formular cu multe câmpuri devine ușor de citit dacă împărțim câmpurile în **grupuri** (`GroupBox`): cartea, autorii, exemplarele. Pentru o listă ordonată aleasă dintr-o listă mai mare se folosesc de obicei două `ListBox`-uri și butoane între ele: → adaugă, ← scoate, ↑ și ↓ schimbă ordinea.

Lista din dreapta este legată de o **`BindingList<T>`**. Spre deosebire de `List<T>`, ea anunță controlul legat la fiecare adăugare, ștergere sau mutare, iar `ListBox`-ul se redesenează singur.

Pentru numere, `NumericUpDown` acceptă doar valori între `Minimum` și `Maximum`, cu `DecimalPlaces` zecimale. Pentru valorile opționale (anul, numărul de pagini) folosim `TextBox`: un câmp gol înseamnă „necunoscut”, ceea ce `NumericUpDown` nu poate exprima.

### În proiect

`BookEditForm` (`src/ELibrary.App/BookEditForm.cs`):

```csharp
// autorii cartii: BindingList anunta lista legata (ListBox) la fiecare adaugare, stergere sau mutare
private readonly BindingList<AuthorItem> _selectedAuthors = [];
...
private void MoveSelectedAuthor(int step)
{
    int index = selectedListBox.SelectedIndex;
    int target = index + step;
    if (index < 0 || target < 0 || target >= _selectedAuthors.Count) return;
    AuthorItem author = _selectedAuthors[index];
    _selectedAuthors.RemoveAt(index);
    _selectedAuthors.Insert(target, author);
    selectedListBox.SelectedIndex = target;
}
```

Butoanele cu săgeți au texte explicative (`ToolTip`) care apar când mouse-ul stă deasupra lor. Un dublu clic pe un autor din stânga îl adaugă.

Textul scris în câmpurile numerice se convertește cu `int.TryParse`, care nu aruncă excepții: un text greșit devine o eroare de validare. Erorile de conversie și cele ale regulilor (`NewBookValidator`, în `ELibrary.Core`) se afișează împreună, în ordinea câmpurilor:

```csharp
private static int? ParseOptionalInt(string text, string field, string label, List<ValidationError> errors)
{
    if (string.IsNullOrWhiteSpace(text)) return null;
    if (int.TryParse(text.Trim(), out int value)) return value;
    errors.Add(new(field, $"{label} trebuie să fie un număr întreg."));
    return null;
}
```

După salvare, catalogul șterge filtrele, recitește lista, selectează cartea nouă și scrie codurile exemplarelor sub tabel.

### Rezultat

Formularul completat pentru o carte cu doi autori și trei exemplare:

![Formularul cărții noi](img/08-carte-noua.png)

Fără titlu, domeniu și autori, cu anul „20x6” și 0 pagini, formularul arată cinci erori și nu trimite nimic la server:

![Erorile formularului](img/08-carte-noua-erori.png)

După **Salvează**, cartea apare în catalog, cu exemplarele noi:

![Cartea adăugată în catalog](img/08-catalog-carte-adaugata.png)

> [!NOTE]
> **Captura modifică baza de test**
>
> Ultima captură salvează cartea în baza de test. Formularul modal blochează apelul `PerformClick`, așa că instrumentul de capturi îl completează dintr-un `Timer`, care rulează în bucla de mesaje a ferestrei modale (`scripts/Capturi/Ferestre.cs`). `tests/ruleaza.ps1` recreează baza la fiecare rulare, deci testele pornesc tot de la datele inițiale.

## 8.7 Capcane frecvente

> [!WARNING]
> **Atenție**
>
> - **Mai multe comenzi fără tranzacție**: o eroare la mijloc lasă date pe jumătate scrise.
> - **`Commit` uitat**: la închiderea conexiunii, tranzacția neconfirmată se anulează, iar datele „salvate” dispar fără nicio eroare.
> - **`throw ex;` în loc de `throw;`**: se pierde locul în care a apărut eroarea.
> - **Tranzacții lungi**: o tranzacție deschisă cât timp utilizatorul completează formularul ține blocările minute întregi. Deschideți tranzacția doar pe durata salvării.
> - **`ex.Number` verificat la o comandă cu legare în tablou**: codul este 24381, iar eroarea reală este în `ex.Errors`.
> - **`MAX + 1` fără blocare**: doi utilizatori primesc același cod.

## 8.8 Testează

1. Rulați testele: `powershell -ExecutionPolicy Bypass -File tests/ruleaza.ps1` (156 de teste).
2. Adăugați din aplicație o carte cu doi autori și verificați în SQL Developer liniile din `carti`, `carti_autori` (cu `ordine`) și `exemplare`.
3. Comentați temporar `transaction.Rollback();` și rulați testul `Add_MissingAuthor_RollsBackEverything`: ce se întâmplă? (Indiciu: tranzacția neconfirmată se anulează și la închiderea conexiunii.) Apoi comentați și linia `BeginTransaction`, împreună cu `Commit` și `Rollback`: ce rămâne acum în baza de date?
4. Deschideți două sesiuni SQL Developer. În prima rulați `LOCK TABLE exemplare IN EXCLUSIVE MODE;`, apoi salvați o carte din aplicație: ce observați până la `ROLLBACK` în prima sesiune?

## 8.9 Lucrează singur

Pornind de la `etapa-08`, construiți **fișa cititorului**: din lista cititorilor, butonul **Fișa** deschide o fereastră cu datele cititorului, calificativul (funcția `calificativ_cititor`), istoricul împrumuturilor (în curs și încheiate) și penalitățile. Selectarea unei penalități neplătite activează butonul **Încasează**, care completează data plății. Verificați cu testele din `etapa-09`.

## 8.10 Verificați-vă înțelegerea

> [!NOTE]
> **Verificați-vă înțelegerea**
>
> 1. Ce s-ar întâmpla, fără tranzacție, dacă al doilea autor nu există?
> 2. De ce `Add` deschide tranzacția doar în momentul salvării, nu la deschiderea formularului?
> 3. Ce avantaj are legarea în tablou față de trei execuții ale aceleiași comenzi?
> 4. De ce nu folosim o secvență pentru codurile de inventar?

<details>
<summary>Răspunsuri</summary>

**1.** Linia din `carti` și primul autor ar rămâne confirmate (*autocommit*), deci catalogul ar avea o carte cu un singur autor și fără exemplare.

**2.** O tranzacție deschisă ține blocări (aici, pe tabela `exemplare`). Dacă ar începe la deschiderea formularului, ceilalți bibliotecari ar aștepta cât timp utilizatorul completează câmpurile.

**3.** Comanda pleacă la server o singură dată: un singur drum dus-întors, indiferent de numărul de linii.

**4.** O secvență nu garantează numere consecutive: un număr luat într-o tranzacție anulată se pierde. Biblioteca vrea coduri fără goluri.

</details>

## 8.11 Ce s-a schimbat

```powershell
git diff --stat etapa-07 etapa-08
```

Etapa adaugă:
- în `ELibrary.Core`: modelele `NewBook`, `NewBookResult`, `Publisher`, `AuthorItem`, regulile `NewBookValidator` și codurile `InventoryCodes`;
- în `ELibrary.Data`: depozitul `BookRepository` (tranzacția, legarea în tablou, blocarea) și tratarea `ORA-24381` în `DatabaseErrors`;
- în `ELibrary.App`: formularul `BookEditForm` și butonul **Carte nouă...** din catalog;
- testele `NewBookValidatorTests` și `BookRepositoryTests`;
- în `scripts/Capturi`: completarea formularelor modale dintr-un `Timer`.
