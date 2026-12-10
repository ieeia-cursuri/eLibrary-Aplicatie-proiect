# Lucrarea 5. Fereastra catalogului: DataGridView, căutare și filtre

> [!IMPORTANT]
> **Obiectivele lucrării**
>
> - construiți un formular cu controale așezate prin andocare (*docking*) și `TableLayoutPanel`;
> - afișați o listă de obiecte într-un `DataGridView`, legată prin `BindingSource`;
> - căutați „din mers”, cu o întârziere de 300 ms (`Timer`), fără să trimiteți o interogare la fiecare tastă;
> - legați două tabele în relația master–detaliu: cartea selectată și exemplarele ei;
> - formatați celulele (stare, culori, numere și date în format românesc);
> - deschideți ferestre nemodale, o singură dată fiecare.

## 5.1 Obiectivul etapei

Aplicația capătă prima fereastră de lucru: **Catalogul**. Bibliotecarul scrie o parte din titlu sau din numele autorului, alege eventual un domeniu și vede imediat cărțile găsite, cu numărul de exemplare disponibile. Când selectează o carte, sub listă apar exemplarele ei: codul de inventar, starea, dacă este împrumutat, raftul și prețul. Toate datele vin din `CatalogRepository` (Lucrarea 4): fereastra nu conține nicio linie de SQL.

## 5.2 Ce trebuie să știi dinainte

> [!NOTE]
> **Înainte de a începe**
>
> Porniți de la `etapa-04`. Recitiți secțiunile 1.5 (fișierul `*.Designer.cs`) și 1.6 (evenimente) din Lucrarea 1, apoi metodele `Search`, `GetDomains` și `GetCopies` din Lucrarea 4.

Din Lucrarea 2 folosim enumerarea `CopyState` și clasa `Copy`, iar din Lucrarea 3 traducerea erorilor Oracle (`DatabaseErrors.Describe`).

## 5.3 Așezarea controalelor: Dock, TableLayoutPanel, SplitContainer

### Teorie

O fereastră care se poate redimensiona nu își așază controalele la coordonate fixe. Windows Forms oferă trei mecanisme:

- **`Anchor`** (ancorarea) leagă marginile controlului de marginile părintelui: un buton ancorat `Bottom, Right` rămâne în colțul din dreapta-jos.
- **`Dock`** (andocarea) lipește controlul de o margine a părintelui (`Top`, `Bottom`, `Left`, `Right`) sau îl întinde pe tot spațiul rămas (`Fill`). Controalele se andochează în ordinea inversă adăugării în `Controls`: cel adăugat ultimul ocupă primul marginea.
- **Containerele de așezare**: `TableLayoutPanel` așază controalele într-un tabel cu coloane de lățime fixă, automată (`AutoSize`) sau procentuală; `SplitContainer` împarte spațiul în două panouri, cu o bară care se poate trage cu mouse-ul.

```
+------------------------------------------------------------+
| Caută: [______________________]  Domeniu: [___________ v]  |  TableLayoutPanel, Dock = Top
+------------------------------------------------------------+
| Titlu | Autori | Domeniu | Anul | Exemplare | Disponibile  |  SplitContainer.Panel1
| ...                                                        |    DataGridView, Dock = Fill
| 29 de cărți, 41 de exemplare disponibile                   |    Label, Dock = Bottom
+============================================================+  <- bara mobilă
| Exemplarele cărții „Ion”                                   |  SplitContainer.Panel2
| Cod | Starea | Situația | Raftul | Prețul | Achiziționat    |    Label (Top) + DataGridView (Fill)
+------------------------------------------------------------+
```

### În proiect

Bara de filtre este un `TableLayoutPanel` cu patru coloane: două etichete cu lățime automată și cele două câmpuri, care împart restul în proporția 60% / 40% (`src/ELibrary.App/CatalogForm.Designer.cs`):

```csharp
filterPanel.ColumnCount = 4;
filterPanel.ColumnStyles.Add(new ColumnStyle());                        // eticheta „Caută”
filterPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));   // câmpul de căutare
filterPanel.ColumnStyles.Add(new ColumnStyle());                        // eticheta „Domeniu”
filterPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));   // lista domeniilor
filterPanel.Dock = DockStyle.Top;
...
splitContainer.Dock = DockStyle.Fill;
splitContainer.Orientation = Orientation.Horizontal;   // un panou sus, unul jos
...
Controls.Add(splitContainer);   // adăugat primul: ocupă spațiul rămas
Controls.Add(filterPanel);      // adăugat ultimul: ia primul marginea de sus
```

Caracterul `&` din textul etichetelor („`&Caută`”, „`&Domeniu:`”) definește tasta de acces: **Alt+C** mută cursorul în controlul care urmează etichetei în ordinea `TabIndex`, adică în câmpul de căutare.

### Rezultat

Fereastra se poate mări, micșora și maximiza: câmpul de căutare și lista domeniilor se lățesc proporțional, tabelul cărților ocupă tot spațiul, iar bara dintre cele două tabele se poate trage în sus sau în jos.

## 5.4 DataGridView și legarea datelor

### Teorie

`DataGridView` afișează date sub formă de tabel. Îl putem umple rând cu rând (`Rows.Add(...)`), dar mai simplu și mai sigur este să-l **legăm** (*data binding*) de o listă de obiecte: fiecare obiect devine un rând, iar fiecare coloană citește o proprietate a obiectului, indicată prin `DataPropertyName`.

Între listă și tabel punem un **`BindingSource`**, un intermediar care:
- ține **elementul curent** (`Current`) și anunță schimbarea lui prin evenimentul `CurrentChanged`;
- permite înlocuirea listei (`DataSource = ...`) fără a reconfigura tabelul;
- se poate lega la mai multe controale simultan, care rămân sincronizate.

Implicit, `DataGridView` generează câte o coloană pentru fiecare proprietate publică (`AutoGenerateColumns = true`). Pentru o interfață îngrijită, oprim generarea și definim coloanele: antete în română, lățimi, alinieri, formate.

### În proiect

Coloanele tabelului cărților sunt definite în Designer; `Titlu` și `Autori` folosesc `AutoSizeMode = Fill` și împart lățimea rămasă după ponderile `FillWeight`:

```csharp
booksGrid.AutoGenerateColumns = false;
booksGrid.DataSource = booksBindingSource;
booksGrid.ReadOnly = true;
booksGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
...
titleColumn.DataPropertyName = "Title";       // proprietatea CatalogItem.Title
titleColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
titleColumn.FillWeight = 55F;
titleColumn.HeaderText = "Titlu";
...
yearColumn.DataPropertyName = "Year";
numberStyle.Alignment = DataGridViewContentAlignment.MiddleRight;   // numerele, la dreapta
yearColumn.DefaultCellStyle = numberStyle;
```

În cod, încărcarea datelor înseamnă doar înlocuirea listei din `BindingSource` (`src/ELibrary.App/CatalogForm.cs`):

```csharp
private void LoadBooks()
{
    var domain = (Domain?)domainComboBox.SelectedItem;
    int? domainId = domain is null || domain.Id == 0 ? null : domain.Id;

    Cursor = Cursors.WaitCursor;
    try
    {
        IReadOnlyList<CatalogItem> books = _catalog.Search(searchTextBox.Text, domainId);
        booksBindingSource.DataSource = books;
        summaryLabel.Text = CatalogSummary.Describe(books);
        ...
    }
    catch (Exception ex)
    {
        ShowError(ex);
    }
    finally
    {
        Cursor = Cursors.Default;
    }
}
```

Lista domeniilor se leagă la fel: `ComboBox.DataSource` primește o listă de `Domain`, iar textul afișat este `ToString()`, adică `DisplayName` (numele indentat după nivel, Lucrarea 4). Prima linie este un domeniu „fals”, cu `Id = 0`, care înseamnă „fără filtru”:

```csharp
private static readonly Domain AllDomains = new(0, "(toate domeniile)", 1, null);
...
var domains = new List<Domain> { AllDomains };
domains.AddRange(_catalog.GetDomains());
domainComboBox.DataSource = domains;
```

`DropDownStyle = DropDownList` împiedică scrierea unui text oarecare în listă: utilizatorul poate doar alege.

### Rezultat

La deschidere, catalogul afișează toate cele 29 de cărți, în ordinea alfabetică românească.

![Catalogul, cu toate cărțile și exemplarele cărții „Ion”](img/05-catalog.png)

## 5.5 Căutarea din mers, cu întârziere

### Teorie

Evenimentul `TextChanged` al unui `TextBox` apare la **fiecare** caracter scris. Dacă am căuta la fiecare eveniment, cuvântul „rebreanu” ar trimite 8 interogări, iar fereastra s-ar bloca puțin după fiecare literă. Soluția obișnuită se numește *debouncing* (întârzierea reacției): pornim un cronometru la fiecare tastă și căutăm abia când utilizatorul face o pauză.

`System.Windows.Forms.Timer` declanșează evenimentul `Tick` după `Interval` milisecunde, **pe firul interfeței**, deci în `Tick` putem modifica direct controalele.

> [!TIP]
> **De reținut**
>
> Există mai multe clase `Timer` în .NET. În formulare folosiți `System.Windows.Forms.Timer`: celelalte (`System.Timers.Timer`, `System.Threading.Timer`) rulează pe alt fir, iar modificarea controalelor de pe alt fir aruncă `InvalidOperationException` (Lucrarea 11).

### În proiect

`searchTimer` are `Interval = 300`. Fiecare literă repornește numărătoarea; dacă trec 300 ms fără o literă nouă, `Tick` oprește cronometrul și caută:

```csharp
private void searchTextBox_TextChanged(object sender, EventArgs e)
{
    searchTimer.Stop();
    searchTimer.Start();
}

private void searchTimer_Tick(object sender, EventArgs e)
{
    searchTimer.Stop();
    LoadBooks();
}
```

Pentru lista domeniilor folosim `SelectionChangeCommitted`, nu `SelectedIndexChanged`: primul apare doar când **utilizatorul** alege un domeniu, nu și când codul schimbă selecția (de exemplu, la `DataSource = domains`). Astfel nu căutăm de două ori la deschiderea ferestrei. Tasta **Esc** în câmpul de căutare îl golește (`searchTextBox_KeyDown`).

### Rezultat

Scrieți `rebreanu`: după o scurtă pauză rămân cele două cărți ale lui Liviu Rebreanu. Căutarea nu ține seama de diacritice și de literele mari (Lucrarea 4), deci `REBREANU` sau `padurea` dau același rezultat.

![Căutarea „rebreanu”](img/05-catalog-cautare.png)

Alegeți domeniul **Informatică**: apar cele 7 cărți din Informatică și din subdomeniile ei, Baze de date și Programare. Prima carte, „Baze de date relaționale. Culegere de probleme”, nu are încă exemplare: ambele coloane arată 0.

![Filtrul după domeniul Informatică](img/05-catalog-domeniu.png)

## 5.6 Master–detaliu: cartea și exemplarele ei

### Teorie

O relație **master–detaliu** (*master–detail*) afișează în două controale date legate printr-o relație unu-la-mulți: rândul selectat în tabelul *master* (cartea) determină rândurile tabelului *detaliu* (exemplarele ei, legate prin cheia străină `exemplare.id_carte`). Aceeași idee apare în baza de date ca `JOIN` între `carti` și `exemplare`.

Detaliul se poate citi **la cerere** (o interogare la fiecare selecție) sau **dinainte** (toate exemplarele, filtrate apoi în memorie). Pentru un catalog real, citirea la cerere aduce doar datele afișate.

### În proiect

`BindingSource` anunță schimbarea cărții curente prin `CurrentChanged`. Handler-ul citește exemplarele cărții prin depozit și le leagă de al doilea tabel:

```csharp
private void booksBindingSource_CurrentChanged(object sender, EventArgs e)
{
    if (booksBindingSource.Current is not CatalogItem book)
    {
        copiesBindingSource.DataSource = new List<Copy>();
        copiesLabel.Text = "Exemplarele cărții selectate";
        return;
    }
    try
    {
        copiesBindingSource.DataSource = _catalog.GetCopies(book.BookId);
        copiesLabel.Text = $"Exemplarele cărții „{book.Title}”";
    }
    catch (Exception ex)
    {
        ShowError(ex);
    }
}
```

Situația exemplarului este o proprietate calculată a clasei `Copy` din `ELibrary.Core`, deci se poate testa fără fereastră și fără bază de date (`src/ELibrary.Core/Models/Copy.cs`):

```csharp
public string StatusText =>
    !State.IsLendable() ? $"indisponibil ({State.DisplayName()})" :
    IsOnLoan ? "împrumutat" : "disponibil";
```

### Rezultat

Selectând „Ion” apar cele 4 exemplare: BIB-0001 împrumutat, BIB-0002 și BIB-0004 disponibile, BIB-0003 casat. Coloana **Disponibile** a cărții arată 2, adică exact exemplarele marcate „disponibil”. Cele două numere vin din locuri diferite (vederea `v_catalog`, respectiv tabela `exemplare`), deci potrivirea lor verifică și datele.

## 5.7 Formatarea celulelor și cultura aplicației

### Teorie

Valoarea unei celule trece prin **formatare** înainte de afișare:
- formatul fix al coloanei, din `DefaultCellStyle.Format`: `N2` pentru numere cu două zecimale, `dd.MM.yyyy` pentru date;
- evenimentul **`CellFormatting`**, apelat pentru fiecare celulă desenată. În el putem schimba textul afișat (`e.Value`) și stilul (`e.CellStyle`: culoare, font), fără să modificăm obiectul legat.

Separatorul zecimal, numele lunilor și ordinea alfabetică depind de **cultura** (*culture*) firului de execuție, `CultureInfo.CurrentCulture`, care implicit vine din setările Windows. Pe un calculator configurat în engleză, prețul apare `79.70`. Ca aplicația să arate la fel pe orice calculator, îi fixăm cultura `ro-RO`.

### În proiect

Cultura se fixează o singură dată, la pornire (`src/ELibrary.App/AppCulture.cs`, apelată din `Program.Main`):

```csharp
public static readonly CultureInfo Romanian = CultureInfo.GetCultureInfo("ro-RO");

public static void Apply()
{
    // pentru firul curent si pentru toate firele create de acum inainte
    CultureInfo.DefaultThreadCurrentCulture = Romanian;
    CultureInfo.DefaultThreadCurrentUICulture = Romanian;
    CultureInfo.CurrentCulture = Romanian;
    CultureInfo.CurrentUICulture = Romanian;
}
```

`CellFormatting` traduce starea exemplarului (`CopyState.Good` → „bun”) și colorează situația; pentru tabelul cărților, cărțile fără exemplare disponibile apar cu gri:

```csharp
private void copiesGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
{
    if (copiesGrid.Rows[e.RowIndex].DataBoundItem is not Copy copy) return;

    if (copiesGrid.Columns[e.ColumnIndex] == copyStateColumn)
    {
        e.Value = copy.State.DisplayName();
        e.FormattingApplied = true;   // textul este final, nu se mai aplica alt format
    }
    else if (copiesGrid.Columns[e.ColumnIndex] == copyStatusColumn)
    {
        e.CellStyle!.ForeColor = copy.IsAvailable ? Color.ForestGreen : Color.Firebrick;
    }
}
```

> [!WARNING]
> **Atenție**
>
> `CellFormatting` se apelează foarte des (la fiecare redesenare, pentru fiecare celulă vizibilă). Nu citiți date din baza de date în el și nu faceți calcule lungi: folosiți doar obiectul rândului (`DataBoundItem`).

### Rezultat

Prețurile apar `79,70`, iar datele `08.06.2013`. Situația exemplarelor este colorată (verde: disponibil, roșu: împrumutat sau indisponibil), iar rândul unei cărți fără exemplare disponibile este gri (prima carte din captura filtrului Informatică, când nu este selectată).

## 5.8 Textele interfeței și acordul cu numeralul

### Teorie

În limba română, substantivul de după un numeral primește prepoziția „de” de la 20 în sus: „19 cărți”, dar „20 de cărți”. Regula se aplică după ultimele două cifre: „101 cărți”, „120 de cărți”. Pentru 0 folosim tot „de” („0 de cărți” în rezumatele numerice). Un text greșit („1 cărți”, „29 cărți”) face interfața să pară neîngrijită.

Astfel de reguli țin de **logica de prezentare**, nu de fereastră. Dacă le punem în `ELibrary.Core`, le putem testa unitar.

### În proiect

`src/ELibrary.Core/RomanianText.cs`:

```csharp
public static string Count(int n, string singular, string plural)
{
    if (n == 1) return $"1 {singular}";
    int lastTwo = Math.Abs(n) % 100;
    bool withDe = n == 0 || lastTwo == 0 || lastTwo >= 20;
    return withDe ? $"{n} de {plural}" : $"{n} {plural}";
}
```

Rezumatul de sub tabel (`src/ELibrary.Core/CatalogSummary.cs`) o folosește de două ori:

```csharp
public static string Describe(IReadOnlyCollection<CatalogItem> items)
{
    if (items.Count == 0) return "Nicio carte nu corespunde căutării.";
    int available = items.Sum(i => i.Available);
    return $"{RomanianText.Count(items.Count, "carte", "cărți")}, " +
           $"{RomanianText.Count(available, "exemplar disponibil", "exemplare disponibile")}";
}
```

Testele (`tests/ELibrary.Tests/Core/CatalogSummaryTests.cs`) verifică pragurile regulii și situațiile exemplarelor:

```csharp
[Theory]
[InlineData(0, "0 de cărți")]
[InlineData(1, "1 carte")]
[InlineData(19, "19 cărți")]
[InlineData(20, "20 de cărți")]
[InlineData(101, "101 cărți")]
[InlineData(120, "120 de cărți")]
public void Count_UsesDeFromTwenty(int n, string expected)
{
    Assert.Equal(expected, RomanianText.Count(n, "carte", "cărți"));
}
```

### Rezultat

Sub tabel apar „29 de cărți, 41 de exemplare disponibile” (tot catalogul), „2 cărți, 3 exemplare disponibile” (căutarea „rebreanu”), „7 cărți, 8 exemplare disponibile” (Informatică), iar pentru o căutare fără rezultat, „Nicio carte nu corespunde căutării.”

## 5.9 Ferestre nemodale, deschise o singură dată

### Teorie

O fereastră se deschide în două feluri:
- **modal**, cu `ShowDialog()`: blochează fereastra care a deschis-o până la închidere, iar apelul se întoarce abia atunci, cu un `DialogResult`. Se potrivește pentru întrebări și formulare de editare (fereastra „Despre conexiune” din Lucrarea 3).
- **nemodal**, cu `Show()`: apelul se întoarce imediat, iar utilizatorul lucrează în paralel în ambele ferestre. Se potrivește pentru ferestrele de lucru: catalogul poate rămâne deschis cât timp bibliotecarul înregistrează un împrumut.

O fereastră nemodală se eliberează singură la închidere; una modală trebuie eliberată de cel care a deschis-o (de aceea `using var form = ...; form.ShowDialog(this);`).

### În proiect

Meniul **Catalog → Caută cărți...** (scurtătura **Ctrl+F**) deschide catalogul nemodal. Dacă este deja deschis, nu creăm a doua fereastră, ci o aducem în față. `Application.OpenForms` conține toate ferestrele deschise ale aplicației (`src/ELibrary.App/MainForm.cs`):

```csharp
private void ShowSingle<T>(Func<T> create) where T : Form
{
    T? open = Application.OpenForms.OfType<T>().FirstOrDefault();
    if (open is not null)
    {
        if (open.WindowState == FormWindowState.Minimized) open.WindowState = FormWindowState.Normal;
        open.Activate();
        return;
    }
    T form = create();
    form.Show(this);   // Show, nu ShowDialog: putem lucra in paralel si in fereastra principala
}
```

`Show(this)` face catalogul fereastră *deținută* (*owned*) de fereastra principală: rămâne deasupra ei, se minimizează și se închide odată cu ea. Metoda este generică, așa că o vom folosi și pentru ferestrele din lucrările următoare.

### Rezultat

Apăsați de două ori **Ctrl+F**: rămâne o singură fereastră de catalog. Minimizați-o și apăsați din nou **Ctrl+F**: fereastra revine.

## 5.10 Capcane frecvente

> [!WARNING]
> **Atenție**
>
> - **Coloane duble**: cu `AutoGenerateColumns = true` (implicit), pe lângă coloanele definite apar și coloane pentru toate proprietățile (`BookId`, `Language`...). Setați `AutoGenerateColumns = false` înainte de `DataSource`.
> - **`DataPropertyName` scris greșit**: coloana rămâne goală, fără nicio eroare. Verificați numele proprietății.
> - **Căutare la fiecare tastă**: interfața „sacadează”, iar serverul primește interogări inutile. Folosiți un `Timer`.
> - **`SelectedIndexChanged` în loc de `SelectionChangeCommitted`**: evenimentul apare și la încărcarea listei, deci căutarea rulează de două ori.
> - **Lucru lung în `CellFormatting`**: tabelul se derulează greu.
> - **Formatele depind de calculator**: fără o cultură fixată, prețul apare `79.70` sau `79,70` după setările Windows.

## 5.11 Testează

1. Rulați aplicația: `dotnet run --project src/ELibrary.App` (baza de lucru pornită cu `docker compose up -d`). Deschideți **Catalog → Caută cărți...** și reproduceți cele trei capturi.
2. Rulați testele: `powershell -ExecutionPolicy Bypass -File tests/ruleaza.ps1`. Rezultatul: 103 teste trecute.
3. Schimbați temporar `searchTimer.Interval` la 2000 și observați întârzierea. Apoi ștergeți apelul `searchTimer.Stop()` din `searchTimer_Tick`: ce se întâmplă după o căutare?
4. Comentați linia `AppCulture.Apply();` din `Program.cs`. Cum apar prețurile pe calculatorul vostru?

## 5.12 Lucrează singur

Pornind de la `etapa-05`, construiți **fereastra cititorilor**: un tabel cu cititorii (nume, categorie, e-mail, telefon, activ) și un câmp de căutare după nume. Butoanele **Adaugă** și **Modifică** deschid un formular modal de editare care validează datele cu `ReaderValidator` (Lucrarea 2) și afișează erorile lângă câmpuri. Salvați cititorul în baza de date cu `INSERT` și `UPDATE`. Verificați cu testele din `etapa-06`.

## 5.13 Verificați-vă înțelegerea

> [!NOTE]
> **Verificați-vă înțelegerea**
>
> 1. De ce folosim un `BindingSource` între listă și `DataGridView`?
> 2. Ce se întâmplă dacă scrieți „morometii” foarte repede? Dar dacă faceți o pauză după „moro”?
> 3. De ce `CatalogSummary` și `RomanianText` sunt în `ELibrary.Core`, nu în `CatalogForm`?
> 4. Când folosiți `Show()` și când `ShowDialog()`?

<details>
<summary>Răspunsuri</summary>

**1.** `BindingSource` ține elementul curent și anunță schimbarea lui (`CurrentChanged`), ceea ce face posibilă relația master–detaliu. În plus, putem înlocui lista (`DataSource = ...`) fără să reconfigurăm tabelul.

**2.** Dacă scrieți repede, fiecare literă repornește cronometrul și se face o singură căutare, la final. Dacă faceți o pauză mai lungă de 300 ms după „moro”, se face o căutare pentru „moro” și apoi încă una pentru „morometii”.

**3.** Sunt reguli de prezentare care nu depind de controale. În `ELibrary.Core` le putem testa unitar, fără fereastră și fără bază de date, și le putem folosi din mai multe ferestre.

**4.** `ShowDialog()` pentru întrebări și formulare la care așteptăm un răspuns înainte de a continua (editarea unui cititor); `Show()` pentru ferestrele de lucru care rămân deschise în paralel (catalogul).

</details>

## 5.14 Ce s-a schimbat

```powershell
git diff --stat etapa-04 etapa-05
```

Etapa adaugă:
- în `ELibrary.Core`: `RomanianText`, `CatalogSummary` și proprietatea `Copy.StatusText`;
- în `ELibrary.App`: fereastra `CatalogForm`, meniul **Catalog** și cultura `AppCulture`;
- testele `CatalogSummaryTests`;
- în `scripts/Capturi`: acțiuni după încărcare (scrierea în câmpuri, selectarea unui rând), pentru capturile lecției.
