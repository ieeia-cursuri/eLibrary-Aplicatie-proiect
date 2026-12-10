# Lucrarea 9. Fișa cititorului: master–detaliu și penalități

> [!IMPORTANT]
> **Obiectivele lucrării**
>
> - construiți o fereastră master–detaliu: datele cititorului sus, istoricul și penalitățile în tab-uri;
> - apelați o funcție PL/SQL direct dintr-o interogare și citiți o vedere de situație;
> - afișați valori calculate la momentul desenării (coloane nelegate);
> - modificați o linie în siguranță când lucrează mai mulți utilizatori (`UPDATE` condiționat);
> - reîmprospătați datele master după o modificare în detalii.

## 9.1 Obiectivul etapei

Din lista cititorilor, butonul **Fișa...** deschide fișa unui cititor. Sus apar datele lui, regulile categoriei, calificativul și situația curentă: câte cărți are, câte sunt restante, cât are de plătit și dacă poate împrumuta. Dedesubt, două tab-uri arată toate împrumuturile lui și toate penalitățile. O penalitate neplătită se poate încasa direct din fișă.

## 9.2 Ce trebuie să știi dinainte

> [!NOTE]
> **Înainte de a începe**
>
> Porniți de la `etapa-08`. Recitiți relația master–detaliu din secțiunea 5.6 și numărul de linii afectate (secțiunea 6.7). În Anexa A (`sql/03_obiecte.sql`), recitiți vederea `v_situatie_cititori` și funcția `calificativ_cititor`.

Calificativul depinde de procentul de cărți returnate cu întârziere: „FOARTE BUN” (niciuna), „BUN” (sub 20%), „SATISFĂCĂTOR” (sub 50%), „NESATISFĂCĂTOR”, iar „FĂRĂ ISTORIC” pentru un cititor care nu a returnat încă nimic.

## 9.3 O funcție PL/SQL într-o interogare

### Teorie

O funcție PL/SQL stocată se poate apela din C# ca subprogram (Lucrarea 7), dar și **direct dintr-un `SELECT`**, ca orice funcție SQL. Pentru fișă avem nevoie de date din mai multe surse: tabelele `cititori` și `categorii_cititori`, vederea `v_situatie_cititori` și funcția `calificativ_cititor`. Le aducem pe toate cu **o singură interogare**, deci cu un singur drum până la server.

Calculele rămân în baza de date, unde sunt scrise și testate o singură dată: aplicația nu știe cum se calculează calificativul sau dacă cititorul poate împrumuta.

### În proiect

`ReaderCardRepository.GetCard` (`src/ELibrary.Data/ReaderCardRepository.cs`):

```csharp
command.CommandText = """
    SELECT c.pk_cititor, c.nume || ' ' || c.prenume AS nume_complet, k.denumire AS categorie,
           c.email, c.telefon, c.data_inscriere, c.activ,
           k.nr_max_imprumuturi, k.zile_imprumut, k.penalitate_zi,
           s.in_curs, s.restante, s.penalitati_neplatite, s.poate_imprumuta,
           calificativ_cititor(c.pk_cititor) AS calificativ
    FROM   cititori c
           JOIN categorii_cititori k  ON k.pk_categorie = c.pk_categorie
           JOIN v_situatie_cititori s ON s.pk_cititor = c.pk_cititor
    WHERE  c.pk_cititor = :id
    """;
```

Rezultatul devine un `record` din `ELibrary.Core` (`ReaderCard`), cu toate câmpurile fișei. Explicația calificativului este un text de interfață, deci stă în `ELibrary.Core` (`ReaderRating.Explain`), testat unitar.

### Rezultat

| Cititor | Împrumuturi în curs | Penalități neplătite | Poate împrumuta | Calificativ |
| --- | --- | --- | --- | --- |
| Popescu Andrei | 1 din 3 | 0,00 lei | DA | SATISFĂCĂTOR |
| Ionescu Maria | 1 din 3, 1 restant | 16,50 lei | NU | BUN |
| Zaharia Paul | 0 din 3 | 0,00 lei | DA | FĂRĂ ISTORIC |

## 9.4 Fereastra master–detaliu cu tab-uri

### Teorie

Când detaliile sunt mai multe liste independente (aici: împrumuturile și penalitățile), le punem în **tab-uri**: `TabControl` conține mai multe `TabPage`, iar fiecare pagină are propriile controale. Datele master stau deasupra, mereu vizibile.

Pentru perechi „etichetă: valoare” folosim un `TableLayoutPanel` cu patru coloane (etichetă, valoare, etichetă, valoare): coloanele etichetelor au lățime automată, iar cele ale valorilor împart restul.

**Culorile** semnalează situațiile care cer atenție: roșu pentru restanțe și datorii, portocaliu pentru un calificativ slab, verde pentru „poate împrumuta”. Culoarea doar întărește textul („NU”, „1 restant”) și nu-l înlocuiește, ca informația să fie clară și pentru cine distinge greu culorile.

### În proiect

`ReaderCardForm` (`src/ELibrary.App/ReaderCardForm.cs`) citește fișa și detaliile, apoi completează etichetele și tab-urile. Titlul fiecărui tab arată numărul de linii:

```csharp
_card = _cards.GetCard(_readerId);
...
ShowCard(_card);

IReadOnlyList<LoanHistoryItem> loans = _cards.GetLoanHistory(_readerId);
loansBindingSource.DataSource = loans;
loansTab.Text = $"Împrumuturi ({loans.Count})";

IReadOnlyList<PenaltyItem> penalties = _cards.GetPenalties(_readerId);
penaltiesBindingSource.DataSource = penalties;
penaltiesTab.Text = $"Penalități ({penalties.Count})";
```

```csharp
ratingValue.Text = card.Rating;
ratingValue.ForeColor = ReaderRating.IsWarning(card.Rating) ? Color.DarkOrange : Color.ForestGreen;
ratingExplainValue.Text = ReaderRating.Explain(card.Rating);
...
canBorrowValue.Text = card.CanBorrow ? "DA" : "NU";
canBorrowValue.ForeColor = card.CanBorrow ? Color.ForestGreen : Color.Firebrick;
```

Fișa se deschide **nemodal** și **fără** `ShowSingle`: bibliotecarul poate avea deschise fișele mai multor cititori, de exemplu ca să le compare.

```csharp
private void cardButton_Click(object sender, EventArgs e)
{
    if (Selected is not ReaderRow row) return;
    new ReaderCardForm(_database, row.Id).Show(this);
}
```

### Rezultat

Fișa lui Popescu Andrei, cu cele 13 împrumuturi. Cele trei returnate cu întârziere apar cu roșu, de aici calificativul „SATISFĂCĂTOR” (3 din 12 returnate, adică 25%):

![Fișa cititorului: împrumuturile](img/09-fisa-cititor.png)

## 9.5 Coloane calculate la afișare

### Teorie

O coloană a tabelului nu trebuie neapărat legată de o proprietate. O coloană **nelegată** (fără `DataPropertyName`) primește valoarea în `CellFormatting`, din obiectul rândului. O folosim când valoarea depinde de ceva din afara obiectului, aici de **data de azi**: un împrumut în curs devine restant fără ca datele lui să se schimbe.

### În proiect

Textul situației este o metodă a modelului, cu data ca parametru, deci se poate testa cu orice dată (`src/ELibrary.Core/Models/ReaderCard.cs`):

```csharp
public int DaysLate(DateTime today) => Math.Max(0, ((ReturnDate ?? today).Date - DueDate.Date).Days);

public string StatusText(DateTime today)
{
    int late = DaysLate(today);
    string days = RomanianText.Count(late, "zi", "zile");
    if (IsOpen) return late == 0 ? "în curs" : $"în curs, restant de {days}";
    return late == 0 ? "returnat" : $"returnat cu {days} întârziere";
}
```

Fereastra o apelează pentru coloana **Situația**, iar rândurile întârziate apar cu roșu:

```csharp
private void loansGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
{
    if (loansGrid.Rows[e.RowIndex].DataBoundItem is not LoanHistoryItem loan) return;
    if (loansGrid.Columns[e.ColumnIndex] == loanStatusColumn)
    {
        e.Value = loan.StatusText(DateTime.Today);
        e.FormattingApplied = true;
    }
    if (loan.DaysLate(DateTime.Today) > 0) e.CellStyle!.ForeColor = Color.Firebrick;
    else if (loan.IsOpen) e.CellStyle!.ForeColor = Color.RoyalBlue;   // in curs, la timp
}
```

> [!WARNING]
> **Atenție**
>
> Prima variantă scotea în evidență împrumuturile în curs cu `e.CellStyle.Font = new Font(..., FontStyle.Bold)`. Un `Font` este o resursă Windows care trebuie eliberată, iar `CellFormatting` rulează la fiecare redesenare: fereastra ar fi creat mii de fonturi. Am folosit o culoare. Dacă aveți nevoie de un font, creați-l o singură dată, ca câmp al formularului.

### Rezultat

Testele `ReaderCardTests` verifică textele pentru o dată fixă (10.12.2026): „în curs, restant de 5 zile”, „returnat cu 1 zi întârziere”, „returnat cu 30 de zile întârziere”.

## 9.6 Încasarea unei penalități: UPDATE condiționat

### Teorie

Doi bibliotecari pot deschide în același timp fișa aceluiași cititor și pot încasa aceeași penalitate. Dacă amândoi execută `UPDATE penalitati SET data_plata = SYSDATE WHERE pk_penalitate = :id`, a doua comandă reușește și ea: penalitatea pare încasată de două ori.

Soluția este să punem în `WHERE` și **starea pe care o vedem pe ecran**: „neplătită”. Dacă între timp altcineva a schimbat-o, comanda nu mai găsește linia și modifică 0 linii. Aceasta este **concurența optimistă**: nu blocăm nimic dinainte și verificăm la scriere că datele nu s-au schimbat. Varianta **pesimistă** blochează linia la citire (`SELECT ... FOR UPDATE`, ca în `pkg_biblioteca.imprumuta`) sau tabela (Lucrarea 8).

### În proiect

```csharp
public bool PayPenalty(int penaltyId)
{
    ...
    command.CommandText = """
        UPDATE penalitati
        SET    data_plata = TRUNC(SYSDATE)
        WHERE  pk_penalitate = :id
        AND    data_plata IS NULL
        """;
    command.Parameters.Add("id", OracleDbType.Int32).Value = penaltyId;
    return command.ExecuteNonQuery() == 1;
}
```

Butonul **Încasează...** este activ doar pentru o penalitate neplătită. După încasare, fișa se citește din nou: se schimbă atât detaliul (penalitatea devine „plătită”), cât și masterul (suma neplătită și, eventual, „Poate împrumuta”):

```csharp
if (!_cards.PayPenalty(penalty.PenaltyId))
{
    // alt bibliotecar a incasat-o intre timp (UPDATE-ul a modificat 0 linii)
    MessageBox.Show(this, "Penalitatea a fost deja încasată.", ...);
}
LoadCard();   // situatia cititorului se schimba: penalitati, poate imprumuta
```

### Rezultat

Fișa Mariei Ionescu, pe tab-ul penalităților: două penalități neplătite, 16,50 lei în total, deci „Poate împrumuta: NU”.

![Fișa cititorului: penalitățile](img/09-fisa-penalitati.png)

Testul `PayPenalty_OnlyOnce` încasează prima penalitate (7,00 lei): primul apel întoarce `true`, al doilea `false`, iar suma neplătită din fișă scade la 9,50 lei. La final, testul reface datele.

## 9.7 Capcane frecvente

> [!WARNING]
> **Atenție**
>
> - **Masterul nereîmprospătat** după o modificare în detalii: fișa ar arăta în continuare „NU” la „Poate împrumuta”, deși penalitatea s-a plătit.
> - **`UPDATE` fără condiția de stare**: o operație făcută de doi utilizatori se înregistrează de două ori.
> - **Obiecte grafice create în `CellFormatting`** (`Font`, `Brush`): resurse care nu se eliberează.
> - **Calcule refăcute în C#** (calificativul, „poate împrumuta”): pot ajunge să difere de cele din baza de date, folosite de pachet.
> - **Data curentă luată în model** (`DateTime.Today` în interiorul clasei): modelul nu se mai poate testa pentru o dată fixă. Primiți data ca parametru.

## 9.8 Testează

1. Rulați testele: `powershell -ExecutionPolicy Bypass -File tests/ruleaza.ps1` (174 de teste).
2. Deschideți fișele lui Popescu Andrei și Zaharia Paul. Verificați calificativele în SQL Developer: `SELECT calificativ_cititor(1), calificativ_cititor(15) FROM dual;`.
3. Încasați o penalitate a Mariei Ionescu. Ce se schimbă în fișă? Ce se schimbă în fereastra **Împrumut nou** când o alegeți ca cititor?
4. Deschideți aceeași fișă de două ori și încasați aceeași penalitate în ambele ferestre: ce mesaj primiți a doua oară?

## 9.9 Lucrează singur

Pornind de la `etapa-09`, construiți fereastra **Rapoarte**: un tabel cu raportul lunar (vederea `v_raport_lunar`: împrumuturi, cititori, returnări întârziate, penalități emise și încasate), un grafic cu bare desenat de voi pentru numărul de împrumuturi pe lună și un buton care salvează raportul într-un fișier CSV. Verificați cu testele din `etapa-10`.

## 9.10 Verificați-vă înțelegerea

> [!NOTE]
> **Verificați-vă înțelegerea**
>
> 1. De ce calificativul se citește din baza de date și nu se calculează în C# din istoricul afișat?
> 2. De ce coloana **Situația** nu este legată de o proprietate?
> 3. Ce întoarce `PayPenalty` dacă penalitatea a fost încasată între timp? De ce nu aruncă o excepție?
> 4. De ce fișa nu folosește `ShowSingle`?

<details>
<summary>Răspunsuri</summary>

**1.** Funcția `calificativ_cititor` este folosită și de alte obiecte ale bazei (pachetul). Un calcul repetat în C# ar putea ajunge să dea alt rezultat după o schimbare a regulii.

**2.** Situația depinde de data de azi, nu doar de obiect. O calculăm la desenare, cu metoda `StatusText(DateTime.Today)`, testată pentru date fixe.

**3.** `false`: `UPDATE`-ul nu găsește nicio linie cu `data_plata IS NULL`, deci modifică 0 linii. Nu este o eroare a bazei de date, ci o situație normală, pe care aplicația o explică utilizatorului.

**4.** Bibliotecarul poate vrea mai multe fișe deschise deodată (cititori diferiți). `ShowSingle` permite o singură fereastră de un tip.

</details>

## 9.11 Ce s-a schimbat

```powershell
git diff --stat etapa-08 etapa-09
```

Etapa adaugă:
- în `ELibrary.Core`: `ReaderCard`, `LoanHistoryItem`, `PenaltyItem` și explicația calificativelor `ReaderRating`;
- în `ELibrary.Data`: depozitul `ReaderCardRepository` (fișa, istoricul, penalitățile, încasarea);
- în `ELibrary.App`: fereastra `ReaderCardForm` și butonul **Fișa...** din lista cititorilor;
- testele `ReaderCardTests` și `ReaderCardRepositoryTests`.
