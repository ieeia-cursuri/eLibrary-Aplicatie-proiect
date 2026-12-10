# Lucrarea 10. Rapoarte și grafice desenate cu GDI+

> [!IMPORTANT]
> **Obiectivele lucrării**
>
> - citiți un raport agregat dintr-o vedere și îl filtrați pe o perioadă;
> - construiți un control propriu, care își desenează singur conținutul cu GDI+;
> - calculați o scară „rotundă” pentru axa unui grafic;
> - salvați un tabel într-un fișier CSV care se deschide corect în Excel.

## 10.1 Obiectivul etapei

Meniul **Rapoarte → Activitatea lunară...** (Ctrl+R) deschide o fereastră cu activitatea bibliotecii lună de lună: împrumuturi, cititori, returnări întârziate, penalități emise și încasate. Sus este un grafic cu bare, pentru seria aleasă dintr-o listă, iar dedesubt tabelul lunilor. Perioada se alege dintr-o listă: ultimele 12 luni, un an anume sau tot istoricul. Butonul **Salvează CSV...** scrie raportul într-un fișier pe care îl deschideți în Excel.

## 10.2 Ce trebuie să știi dinainte

> [!NOTE]
> **Înainte de a începe**
>
> Porniți de la `etapa-09`. Recitiți legarea datelor cu `BindingSource` (secțiunea 5.4) și formatarea celulelor la desenare (secțiunea 9.5). În Anexa A (`sql/03_obiecte.sql`), citiți vederea `v_raport_lunar`.

Vederea `v_raport_lunar` adună datele pe luni, cu `TRUNC(data, 'MM')` (prima zi a lunii). O lună apare în raport dacă în ea s-a făcut un împrumut, s-a emis sau s-a încasat o penalitate. Coloana `luna` este text, de forma `2026-03`.

## 10.3 Raportul dintr-o vedere, filtrat pe perioadă

### Teorie

Un **raport agregat** rezumă multe linii în câteva cifre: aici, toate împrumuturile și penalitățile, câte o linie pe lună. Calculul îl face baza de date, cu `GROUP BY`, în vederea `v_raport_lunar`. Aplicația doar citește rezultatul. Așa, la un raport pe tot istoricul, prin rețea circulă 22 de linii, nu sute de împrumuturi.

Perioada se dă prin două capete, ambele **incluse**. Pentru că lunile au forma `AAAA-LL`, ordinea lor ca text este aceeași cu ordinea cronologică: `'2025-12' < '2026-01'`. De aceea le putem compara direct, cu `>=` și `<=`.

Un capăt lipsă (`NULL`) înseamnă „fără limită”. Condiția `(:de IS NULL OR luna >= :de)` tratează ambele situații cu o singură interogare.

### În proiect

`ReportRepository.GetMonthlyReport` (`src/ELibrary.Data/ReportRepository.cs`):

```csharp
command.CommandText = """
    SELECT luna, nr_imprumuturi, nr_cititori, returnari_intarziate, penalitati_emise, penalitati_incasate
    FROM   v_raport_lunar
    WHERE  (:de IS NULL OR luna >= :de)
    AND    (:la IS NULL OR luna <= :la)
    ORDER  BY luna
    """;
command.Parameters.Add("de", OracleDbType.Varchar2).Value = fromMonth.DbValue();
command.Parameters.Add("la", OracleDbType.Varchar2).Value = toMonth.DbValue();
```

Opțiunile listei **Perioada** le construiește `ReportPeriod.Options` (`src/ELibrary.Core/Models/MonthlyReport.cs`). Primește data de azi și anii care au date, citiți cu `GetYears`:

```csharp
var options = new List<ReportPeriod>
{
    new("Ultimele 12 luni", today.AddMonths(-11).ToString("yyyy-MM", CultureInfo.InvariantCulture),
                            today.ToString("yyyy-MM", CultureInfo.InvariantCulture))
};
options.AddRange(years.OrderDescending().Select(y => new ReportPeriod($"Anul {y}", $"{y}-01", $"{y}-12")));
options.Add(new ReportPeriod("Tot istoricul", null, null));
```

`ReportPeriod` suprascrie `ToString` și întoarce numele perioadei. Așa, lista `ComboBox` legată prin `DataSource` afișează numele fără alte setări.

Fereastra (`src/ELibrary.App/ReportsForm.cs`) leagă lunile de tabel prin `BindingSource` și scrie totalurile perioadei sub tabel. Coloana **Luna** este legată de proprietatea calculată `MonthName` („martie 2026”), nu de textul `2026-03`.

### Rezultat

Pe 10 decembrie 2026, „Ultimele 12 luni” înseamnă `2026-01` … `2026-12`. Pentru „Tot istoricul”, testul `ReportRepositoryTests` verifică faptul că suma împrumuturilor din raport (188) este numărul de linii din tabelul `imprumuturi`. Verifică și că penalitățile emise din raport sunt totalul penalităților din fișele tuturor cititorilor. Așa știm că vederea nu pierde și nu numără de două ori nicio linie.

## 10.4 Un control desenat cu GDI+

### Teorie

**GDI+** (*Graphics Device Interface*) este biblioteca de desenare din Windows. În .NET o folosim prin spațiul de nume `System.Drawing`. Un obiect `Graphics` este „pânza”, iar pe ea desenăm cu metode ca `DrawLine`, `FillRectangle` sau `DrawString`. Liniile se trasează cu un `Pen` (creion), suprafețele se umplu cu un `Brush` (pensulă), iar textul se scrie cu un `Font`.

Un **control propriu** este o clasă derivată din `Control` care suprascrie metoda `OnPaint`. Windows apelează `OnPaint` de fiecare dată când controlul trebuie redesenat: la prima afișare, la redimensionare, după ce altă fereastră l-a acoperit. Controlul nu desenează „o dată pentru totdeauna”. Desenează din nou, la fiecare apel, pornind de la datele pe care le ține în câmpuri. Când datele se schimbă, controlul apelează `Invalidate()`, iar Windows programează o redesenare.

Două detalii fac desenul curat:
- **dubla memorare** (*double buffering*): totul se desenează întâi într-o imagine din memorie, apoi imaginea se copiază pe ecran dintr-o dată, deci desenul nu pâlpâie;
- **eliberarea resurselor**: `Pen`, `Brush` și `Font` sunt resurse Windows. Cele create de noi se pun în `using`, ca să fie eliberate la sfârșitul desenării.

### În proiect

`BarChart` (`src/ELibrary.App/Controls/BarChart.cs`) primește etichetele și valorile prin `SetData` și le desenează în `OnPaint`:

```csharp
public BarChart()
{
    // desenare fara palpaire: totul se deseneaza intr-o imagine din memorie, apoi se copiaza pe ecran
    SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
             ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
    BackColor = Color.White;
}

public void SetData(IReadOnlyList<string> labels, IReadOnlyList<double> values)
{
    if (labels.Count != values.Count) throw new ArgumentException("Fiecare bară are o etichetă și o valoare.");
    _labels = labels;
    _values = values;
    _hover = -1;
    Invalidate();   // cere redesenarea: Windows va apela OnPaint
}
```

Fiecare bară are o „felie” egală din lățimea zonei de desen. Bara ocupă 65% din felie și este centrată. Înălțimea ei este proporțională cu valoarea, raportată la maximul axei. Axa Y a ecranului crește în jos, deci bara pornește de la `plot.Bottom - height`:

```csharp
float slot = (float)plot.Width / _values.Count;
float barWidth = Math.Max(2, slot * 0.65f);
using var barBrush = new SolidBrush(BarColor);
using var hoverBrush = new SolidBrush(ControlPaint.Dark(BarColor));
using var center = new StringFormat { Alignment = StringAlignment.Center };
for (int i = 0; i < _values.Count; i++)
{
    float height = (float)(_values[i] / max * plot.Height);
    var bar = new RectangleF(plot.Left + i * slot + (slot - barWidth) / 2, plot.Bottom - height, barWidth, height);
    g.FillRectangle(i == _hover ? hoverBrush : barBrush, bar);
    ...
}
```

`OnMouseMove` află bara de sub mouse, din poziția X, și o redesenează mai închis. Titlul graficului este proprietatea `Text` a controlului. Un control obișnuit nu se redesenează când i se schimbă textul, așa că `BarChart` suprascrie `OnTextChanged` și apelează `Invalidate()`.

Controlul se folosește în `ReportsForm.Designer.cs` ca orice alt control: `chart = new ELibrary.App.Controls.BarChart();`. După o compilare, apare și în **Toolbox**-ul designerului Visual Studio.

> [!WARNING]
> **Atenție**
>
> Prima compilare a controlului a dat o eroare, nu un avertisment:
>
> ```text
> BarChart.cs(29,19): error WFO1000: Property 'ValueFormat' does not configure the code serialization for its property content
> ```
>
> Designerul scrie în `*.Designer.cs` valorile proprietăților publice ale controalelor. Pentru o proprietate nouă, el trebuie să știe când să o scrie. Atributul `[DefaultValue("N0")]` îi spune valoarea implicită: proprietatea apare în `*.Designer.cs` doar dacă are altă valoare. Pentru o culoare: `[DefaultValue(typeof(Color), "46, 117, 182")]`.

### Rezultat

Fereastra, pentru ultimele 12 luni și seria **Împrumuturi** (luna martie 2026 selectată în tabel). Sub prima lună apare anul. Lunile cu returnări întârziate au cifra cu roșu în tabel (`CellFormatting`, ca în Lucrarea 9):

![Raportul pe ultimele 12 luni](img/10-rapoarte.png)

## 10.5 O scară „rotundă” pentru axă

### Teorie

Liniile ajutatoare ale unui grafic trebuie să aibă valori ușor de citit: 0, 5, 10, 15, nu 0, 4,5, 9, 13,5. Regula folosită de majoritatea programelor de grafice: pasul este 1, 2 sau 5 înmulțit cu o putere a lui 10, iar maximul axei este primul multiplu al pasului care cuprinde cea mai mare valoare.

Algoritmul, pentru aproximativ 5 pași:
1. pasul brut este `max / 5`;
2. ordinul de mărime este `10^floor(log10(pas brut))`;
3. pasul brut, împărțit la ordinul de mărime, dă un număr între 1 și 10. Îl rotunjim în sus la 1, 2, 5 sau 10;
4. maximul axei este `ceil(max / pas) × pas`.

Pentru 22,5 lei: pasul brut este 4,5, ordinul de mărime 1, rotunjit în sus la 5. Maximul axei este 25.

### În proiect

`ChartScale.Nice` (`src/ELibrary.Core/ChartScale.cs`) este în `ELibrary.Core`, nu în controlul de desen. Așa se testează fără nicio fereastră:

```csharp
public static (double Max, double Step) Nice(double maxValue, int targetSteps = 5)
{
    if (maxValue <= 0) return (1, 1);
    double raw = maxValue / targetSteps;
    double magnitude = Math.Pow(10, Math.Floor(Math.Log10(raw)));
    double normalized = raw / magnitude;                     // intre 1 si 10
    double step = (normalized <= 1 ? 1 : normalized <= 2 ? 2 : normalized <= 5 ? 5 : 10) * magnitude;
    return (Math.Ceiling(maxValue / step) * step, step);
}
```

Cazul `maxValue <= 0` contează: o perioadă fără penalități are toate valorile 0, iar fără el am împărți la zero.

### Rezultat

Testul `ChartScale_UsesRoundSteps` verifică valorile de mai jos:

| Valoarea maximă | Maximul axei | Pasul |
|---:|---:|---:|
| 15 | 15 | 5 |
| 22,5 | 25 | 5 |
| 8 | 8 | 2 |
| 101 | 150 | 50 |
| 0 | 1 | 1 |

Graficul penalităților emise pe tot istoricul: cea mai mare valoare este 22,50 lei (iulie 2026), deci axa merge până la 25, din 5 în 5. Valorile de deasupra barelor au o zecimală (`ValueFormat = "N1"`):

![Penalitățile emise pe tot istoricul](img/10-rapoarte-penalitati.png)

## 10.6 Salvarea în CSV

### Teorie

**CSV** (*Comma-Separated Values*) este un fișier text cu câte o linie pe rând de tabel și valorile separate printr-un caracter. Regulile (standardul RFC 4180) sunt simple:
- o valoare care conține separatorul, ghilimele sau un rând nou se pune între ghilimele;
- ghilimelele din interiorul ei se dublează: `Cartea "Ion"` devine `"Cartea ""Ion"""`;
- liniile se termină cu CRLF (`\r\n`).

Pentru Excel în limba română mai sunt două detalii:
- **separatorul**: în română virgula este separatorul zecimal (13,50). Excel folosește atunci `;` între valori;
- **codificarea**: Excel recunoaște un fișier UTF-8 doar dacă acesta începe cu marcajul BOM (*Byte Order Mark*, octeții `EF BB BF`). Fără el, „Împrumuturi” apare ca „ÃŽmprumuturi”.

### În proiect

`CsvWriter` (`src/ELibrary.Core/CsvWriter.cs`) aplică regulile de mai sus. Numerele se scriu în cultura primită, iar sumele au mereu două zecimale:

```csharp
public static string Escape(string value, char separator = ';')
{
    bool quote = value.Contains(separator) || value.Contains('"') || value.Contains('\n') || value.Contains('\r');
    return quote ? "\"" + value.Replace("\"", "\"\"") + "\"" : value;
}

private static string Format(object? value, CultureInfo culture) => value switch
{
    null => "",
    decimal d => d.ToString("0.00", culture),           // 13,50 in ro-RO
    DateTime t => t.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
    IFormattable f => f.ToString(null, culture),
    _ => value.ToString() ?? ""
};
```

Fereastra alege fișierul cu un `SaveFileDialog` și îl scrie cu BOM:

```csharp
saveFileDialog.FileName = $"raport-lunar-{DateTime.Today:yyyy-MM-dd}.csv";
if (saveFileDialog.ShowDialog(this) != DialogResult.OK) return;
...
// UTF-8 cu BOM (marcajul de la inceputul fisierului): Excel recunoaste astfel diacriticele
File.WriteAllText(saveFileDialog.FileName, csv, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
```

Scrierea este într-un `try` cu `catch (IOException)`: dacă fișierul este deschis în Excel, Windows nu permite scrierea, iar utilizatorul primește un mesaj, nu o eroare netratată.

### Rezultat

Raportul pe primele patru luni ale lui 2026, scris de `CsvWriter` din datele bazei de test:

```text
Luna;Împrumuturi;Cititori;Returnări întârziate;Penalități emise;Penalități încasate
2026-01;10;7;1;1,50;4,50
2026-02;14;7;1;1,00;2,50
2026-03;15;10;4;17,00;10,50
2026-04;8;6;1;7,50;7,50
```

Și două valori care au nevoie de ghilimele:

```text
"Rebreanu; Liviu"
"Cartea ""Ion"""
```

## 10.7 Capcane frecvente

> [!WARNING]
> **Atenție**
>
> - **Desenul făcut în afara `OnPaint`** (cu `CreateGraphics()`, la un clic): dispare la prima redesenare a ferestrei. Datele se țin în câmpuri, iar desenul se face numai în `OnPaint`.
> - **`Refresh()` în loc de `Invalidate()`**: `Refresh` redesenează imediat, de fiecare dată. `Invalidate` doar marchează controlul, iar Windows unește mai multe cereri într-o singură redesenare.
> - **`Pen`, `Brush`, `Font` create fără `using`**: resurse Windows care nu se eliberează la timp. Obiectele din `Brushes` și `Pens` (de exemplu `Brushes.Black`) sunt ale sistemului și nu se eliberează.
> - **CSV cu virgulă ca separator** într-un Excel în română: fiecare linie ajunge într-o singură celulă, iar 13,50 se rupe în două.
> - **CSV fără BOM**: diacriticele apar greșit în Excel, deși fișierul este corect.
> - **Totaluri calculate din valorile afișate și rotunjite**: adunați valorile originale (`decimal`), apoi formatați rezultatul.

## 10.8 Testează

1. Rulați testele: `powershell -ExecutionPolicy Bypass -File tests/ruleaza.ps1` (190 de teste).
2. Deschideți **Rapoarte → Activitatea lunară...**. Schimbați perioada și seria. Treceți cu mouse-ul peste bare.
3. Micșorați și măriți fereastra: graficul se redesenează la noua dimensiune (`ResizeRedraw`).
4. Salvați raportul în CSV și deschideți fișierul în Excel. Apoi deschideți-l în Notepad: vedeți separatorul `;` și virgula zecimală.
5. Lăsați fișierul deschis în Excel și salvați din nou, peste el: ce mesaj primiți?
6. Comparați totalurile din bara de jos cu interogarea:

```sql
SELECT SUM(nr_imprumuturi), SUM(penalitati_emise) FROM v_raport_lunar WHERE luna BETWEEN '2026-01' AND '2026-12';
```

## 10.9 Lucrează singur

Pornind de la `etapa-10`, faceți ca ferestrele să nu se blocheze cât timp rulează o interogare. Adăugați metode asincrone (`SearchAsync` în `CatalogRepository`, `GetMonthlyReportAsync` în `ReportRepository`) și folosiți-le cu `async`/`await` în ferestrele **Catalog** și **Rapoarte**. O căutare nouă trebuie să anuleze căutarea anterioară, încă nefinalizată. Verificați cu testele din `etapa-11`.

## 10.10 Verificați-vă înțelegerea

> [!NOTE]
> **Verificați-vă înțelegerea**
>
> 1. De ce raportul se calculează în vedere, cu `GROUP BY`, și nu în C#, din toate împrumuturile?
> 2. De ce se pot compara lunile ca text, cu `>=` și `<=`?
> 3. Ce se întâmplă dacă `SetData` nu apelează `Invalidate()`?
> 4. De ce `ChartScale` este în `ELibrary.Core` și nu în `BarChart`?
> 5. Ce vede utilizatorul în Excel dacă fișierul CSV folosește virgula ca separator?

<details>
<summary>Răspunsuri</summary>

**1.** Prin rețea circulă doar câteva linii (una pe lună), nu sute. Calculul se scrie o singură dată, în SQL, iar baza de date îl face eficient.

**2.** Lunile au forma `AAAA-LL`, cu zerouri în față, deci ordinea alfabetică este aceeași cu cea cronologică.

**3.** Datele noi sunt în câmpuri, dar graficul rămâne cel vechi până când Windows îl redesenează din alt motiv (o redimensionare, de exemplu).

**4.** Este un calcul pur, fără nimic grafic. În `ELibrary.Core` se testează cu teste unitare, fără ferestre.

**5.** Fiecare linie într-o singură celulă, pentru că Excel în română caută `;`. Iar o sumă ca 13,50 ar fi tăiată în două valori.

</details>

## 10.11 Ce s-a schimbat

```powershell
git diff --stat etapa-09 etapa-10
```

Etapa adaugă:
- în `ELibrary.Core`: `MonthlyReport`, `ReportPeriod`, scara graficului `ChartScale` și `CsvWriter`;
- în `ELibrary.Data`: depozitul `ReportRepository`;
- în `ELibrary.App`: controlul `Controls/BarChart`, fereastra `ReportsForm` și meniul **Rapoarte**;
- testele `ReportTests` și `ReportRepositoryTests`.
