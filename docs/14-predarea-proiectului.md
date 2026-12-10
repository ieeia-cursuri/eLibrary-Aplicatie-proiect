# Lucrarea 14. Predarea proiectului

> [!IMPORTANT]
> **Obiectivele lucrării**
>
> - scrieți manualul utilizatorului, pentru bibliotecarii care nu au văzut codul;
> - țineți istoricul versiunilor într-un fișier `CHANGELOG.md`;
> - creați pachetul de livrare cu un script care nu livrează nimic dacă un test pică;
> - pregătiți proiectul pentru cine îl va întreține după voi.

## 14.1 Obiectivul etapei

Un proiect se termină când îl poate folosi și întreține altcineva, fără autorul lui alături. Bibliotecarii au nevoie de un manual. Cine instalează aplicația are nevoie de un pachet și de instrucțiuni. Cine o va repara peste un an are nevoie de istoricul schimbărilor și de un drum sigur de la codul sursă la pachet.

Etapa nu schimbă aplicația: versiunea rămâne 1.0.0. Adaugă documentele și scriptul de livrare, apoi recapitulează ce ați construit în cele 14 lucrări.

## 14.2 Ce trebuie să știi dinainte

> [!NOTE]
> **Înainte de a începe**
>
> Porniți de la `etapa-13`. Recitiți versionarea și publicarea (secțiunile 13.6 și 13.7), rulatorul de teste `tests/ruleaza.ps1` (Lucrarea 0) și instrumentul de capturi `scripts/Capturi` (Lucrarea 1).

## 14.3 Manualul utilizatorului

### Teorie

Documentația unui proiect are mai mulți cititori, iar fiecare caută altceva:

| Cititorul | Ce caută | Unde găsește, în proiectul nostru |
|---|---|---|
| utilizatorul (bibliotecara) | cum face o operație | manualul utilizatorului (Anexa B) |
| cine instalează aplicația | ce copiază și ce configurează | `CITESTE.txt` din pachet |
| programatorul care preia proiectul | cum e construit și de ce | `README.md`, `PLAN.md`, lecțiile, comentariile din cod |

Manualul utilizatorului vorbește în limbajul utilizatorului: „împrumut”, „fișa cititorului”, nu „`LendForm`” sau „`pkg_biblioteca`”. Este organizat după ce vrea să facă utilizatorul, nu după structura codului. Capturile de ecran ajută, dar trebuie să arate aplicația așa cum este acum. O captură veche, cu alt meniu, încurcă mai mult decât lipsa ei.

### În proiect

Manualul este Anexa B (`docs/anexa-b-manual-utilizare.md`). Generatorul îl adaugă în documentul Word după Anexa A, ca pe orice fișier `docs/anexa-*.md`. Are capitole pentru instalare, autentificare, fereastra principală, catalog, cititori, împrumuturi și rapoarte. Ultimul capitol, „Când ceva nu merge”, spune ce face bibliotecara la o eroare și cum găsește jurnalul (Lucrarea 13).

Capturile (`docs/img/b-*.png`) sunt refăcute cu `scripts/Capturi`, pe baza de test, cu aplicația din această etapă:

```powershell
dotnet build scripts/Capturi
foreach ($n in 'autentificare','principala','catalog','cititori','fisa-cititor','imprumut-nou','imprumuturi','carte-noua','rapoarte') {
  scripts/Capturi/bin/Debug/net10.0-windows/Capturi.exe $n "docs/img/b-$n.png"
}
```

Documentația se poate și testa (`tests/ELibrary.Tests/DeliveryTests.cs`):
- `Docs_AllImagesExist`: fiecare figură din lecții și din anexe există în `docs/img`;
- `Lessons_HaveTheStandardSections`: fiecare lecție are capitolele obligatorii (obiectivul, „Testează”, „Lucrează singur”, „Ce s-a schimbat”);
- `Manual_CoversEveryMenu`: manualul descrie fiecare meniu al ferestrei principale.

### Rezultat

Fereastra principală, așa cum apare în manual, pentru administratoarea Avram Laura:

![Fereastra principală, în manualul utilizatorului](img/b-principala.png)

Dacă o lecție nouă uită capitolul „Testează” sau trimite la o captură care nu există, testele pică.

## 14.4 Istoricul versiunilor

### Teorie

Istoricul git (`git log`) arată fiecare commit: sute de pași mici, scriși pentru programatori. Utilizatorul și cine instalează vor să știe altceva: ce s-a schimbat de la versiunea pe care o au. Pentru ei există **istoricul versiunilor** (*changelog*), un fișier `CHANGELOG.md` scris de mână, la fiecare versiune.

Formatul folosit des este *Keep a Changelog*:
- versiunile, de la cea mai nouă la cea mai veche, fiecare cu data: `## [1.0.1] - 2027-01-15`;
- schimbările grupate după tip: **Adăugat**, **Modificat**, **Corectat**, **Eliminat**;
- fraze pentru oameni („Salvarea raportului într-un folder protejat arată un mesaj”), nu mesaje de commit.

Istoricul merge mână în mână cu versionarea semantică (secțiunea 13.6): o intrare doar la **Corectat** înseamnă o versiune `PATCH`, iar ceva **Adăugat** înseamnă o versiune `MINOR`.

### În proiect

`CHANGELOG.md`, în rădăcina proiectului, are versiunea 1.0.0, cu funcțiile aplicației și corectura găsită în Lucrarea 13:

```markdown
## [1.0.0] - 2026-12-10

Prima versiune livrată bibliotecii.

### Adăugat

- Autentificarea bibliotecarilor, cu parole păstrate ca hash PBKDF2, și două roluri: bibliotecar și administrator (Lucrarea 12).
...

### Corectat

- Salvarea raportului lunar într-un folder fără drept de scriere închidea fereastra cu o eroare neprevăzută; acum arată un mesaj (Lucrarea 13).
```

Versiunea este scrisă în două locuri: `Directory.Build.props` (pentru compilator) și `CHANGELOG.md` (pentru oameni). Testul `Changelog_StartsWithTheCurrentVersion` verifică dacă prima versiune din istoric este cea din `Directory.Build.props`. Cine schimbă versiunea și uită istoricul află de la teste.

### Rezultat

Fișierul ajunge în pachetul de livrare, lângă aplicație. Pe GitHub se afișează formatat, ca orice fișier Markdown.

## 14.5 Pachetul de livrare

### Teorie

Livrarea „de mână” (compilez, copiez câteva fișiere, fac o arhivă) merge o dată. A doua oară se uită un pas: testele nu s-au rulat, s-a copiat un fișier vechi sau un fișier cu parole. De aceea, livrarea se face cu un **script**, care face aceiași pași, în aceeași ordine, de fiecare dată.

Scriptul are și o **poartă de calitate** (*quality gate*): un pas care oprește livrarea dacă ceva nu este în regulă. La noi, poarta sunt testele: dacă un test pică, nu se creează niciun pachet.

În pachet intră doar ce trebuie livrat, numit fișier cu fișier. Copierea întregului folder publicat ar lua și ce a ajuns acolo din greșeală.

### În proiect

`scripts/livrare.ps1` face patru pași:
1. citește versiunea din `Directory.Build.props` și verifică dacă `CHANGELOG.md` o descrie;
2. rulează toate testele (`tests/ruleaza.ps1`) și se oprește dacă un test pică;
3. publică aplicația cu profilul `win-x64` (secțiunea 13.7);
4. copiază în `publish/eLibrary-<versiune>-win-x64` aplicația, `appsettings.json`, `CHANGELOG.md` și `CITESTE.txt` (din `scripts/livrare/`) și le arhivează.

Pasul 4, cu comentariul care explică de ce fișierele sunt numite unul câte unul:

```powershell
# 4. pachetul: copiem fisier cu fisier ce se livreaza. Nu copiem tot folderul publicat:
#    acolo poate ajunge appsettings.Local.json, cu parolele proprii ale programatorului.
Copy-Item publish/win-x64/ELibrary.App.exe, publish/win-x64/appsettings.json, CHANGELOG.md, scripts/livrare/CITESTE.txt -Destination $pachet
Compress-Archive -Path "$pachet/*" -DestinationPath $arhiva
```

`appsettings.Local.json` (Lucrarea 3) este copiat la compilare lângă aplicație, deci ajunge și în folderul publicat. Fișierul nu este în Git, dar este pe calculatorul vostru. Testul `DeliveryScript_CopiesOnlyTheFilesToDeliver` verifică dacă linia `Copy-Item` numește fișierele și nu folosește `*`.

`CITESTE.txt` este pentru cine instalează aplicația: ce conține pachetul, unde se scrie adresa serverului Oracle, unde este jurnalul.

### Rezultat

Comanda, rulată cu Docker pornit:

```powershell
powershell -ExecutionPolicy Bypass -File scripts/livrare.ps1
```

```text
eLibrary 1.0.0
Toate testele:
Pornesc serverul de test (elib-app-test, portul 1524)...
...
Test run summary: Passed!
  total: 237
  failed: 0
  succeeded: 237
  skipped: 0
  duration: 27s 708ms
  [OK]   dotnet test
TOATE TESTELE AU TRECUT.
Publicarea aplicatiei...
Pachetul de livrare:
  appsettings.json                  125 octeti
  CHANGELOG.md                    1,497 octeti
  CITESTE.txt                     1,138 octeti
  ELibrary.App.exe           54,859,192 octeti
  publish/eLibrary-1.0.0-win-x64.zip (46.9 MB)
```

Arhiva are 46,9 MB: executabilul, deja comprimat la publicare (secțiunea 13.7), se mai micșorează puțin în arhivă. Numerele sunt afișate cu separatorii din setările Windows ale calculatorului pe care a rulat scriptul.

Dacă un test pică, scriptul se oprește înainte de publicare, cu mesajul „Testele nu au trecut: pachetul nu se creeaza.”, iar în `publish/` nu apare nicio arhivă nouă.

## 14.6 Lista de predare

Înainte de a preda un proiect, verificați fiecare punct. Lista este scrisă pentru eLibrary, dar se potrivește oricărui proiect.

> [!TIP]
> **Lista de predare**
>
> - [ ] Toate testele trec pe un calculator curat: clonați repository-ul în alt folder și rulați `tests/ruleaza.ps1`.
> - [ ] Aplicația pornește doar cu pașii din `README.md`, fără setări ascunse pe calculatorul vostru.
> - [ ] În repository nu există parole reale. Cele de laborator sunt marcate ca atare (`README.md`, `PLAN.md`).
> - [ ] `CHANGELOG.md` descrie versiunea livrată, iar versiunea din `Directory.Build.props` este aceeași.
> - [ ] Pachetul se creează cu `scripts/livrare.ps1` și conține doar fișierele necesare.
> - [ ] Manualul utilizatorului are capturile aplicației livrate.
> - [ ] Deciziile importante sunt în `PLAN.md`, cu motivul lor.
> - [ ] Versiunea livrată are un tag git, ca să se poată reconstrui oricând exact pachetul livrat.

### Întreținerea, după predare

Când bibliotecara raportează o problemă, drumul până la o versiune corectată este același de fiecare dată. Exemplul este greșeala din secțiunea 13.5:

1. **Jurnalul**: se cere fișierul jurnalului din ziua respectivă. Stiva de apeluri arată `ReportsForm.SaveCsv` și `UnauthorizedAccessException`.
2. **Reproducerea**: se repetă pașii pe calculatorul programatorului, cu aceeași versiune (tag-ul ei).
3. **Un test care pică**: unde se poate, se scrie întâi un test care arată greșeala. Testul rămâne și împiedică revenirea ei.
4. **Corectura**: schimbarea cea mai mică care face testul să treacă.
5. **Istoricul și versiunea**: o intrare la **Corectat** în `CHANGELOG.md` și versiunea 1.0.1 în `Directory.Build.props`.
6. **Livrarea**: `scripts/livrare.ps1`, apoi un tag (`v1.0.1`) pentru versiunea livrată.

## 14.7 Recapitulare: ce ați construit

Arhitectura de la începutul îndrumarului (Lucrarea 0) a rămas aceeași. Fiecare lucrare a adăugat câte ceva în straturile ei:

![Arhitectura aplicației eLibrary](img/arhitectura.png)

| Lucrarea | Conceptele | Unde sunt, în cod |
|---|---|---|
| 1 | soluția .NET, prima fereastră, `Designer.cs` | `ELibrary.slnx`, `MainForm` |
| 2 | clase, validare, teste unitare | `ELibrary.Core` |
| 3 | ODP.NET, șirul de conexiune, configurarea | `ConnectionFactory`, `DatabaseConfig` |
| 4 | comenzi cu parametri, depozite | `ELibrary.Data/*Repository` |
| 5 | `DataGridView`, căutare, filtre | `CatalogForm` |
| 6 | formulare de editare, validare, `ErrorProvider` | `ReaderEditForm` |
| 7 | apelul procedurilor PL/SQL, erorile `ORA-20xxx` | `LoanRepository`, `DatabaseErrors` |
| 8 | tranzacții | `BookRepository`, `BookEditForm` |
| 9 | master–detaliu, penalități | `ReaderCardForm` |
| 10 | grafice desenate cu GDI+, export CSV | `Controls/BarChart`, `ReportsForm` |
| 11 | `async`/`await`, anularea | `LatestOperation`, metodele `...Async` |
| 12 | hash-ul parolelor, autentificare, roluri | `Security/`, `LoginForm` |
| 13 | jurnal, erori neprevăzute, publicare | `FileLog`, `ErrorHandling`, `win-x64.pubxml` |
| 14 | manual, istoric, pachet de livrare | `docs/anexa-b-...`, `CHANGELOG.md`, `scripts/livrare.ps1` |

Proiectul are acum:
- 12 ferestre în `ELibrary.App` și aproximativ 4 000 de linii de C# scrise de mână: 1 013 în `ELibrary.Core`, 1 168 în `ELibrary.Data` și 1 788 în `ELibrary.App`. Fișierele `*.Designer.cs` mai au 3 491 de linii;
- 2 128 de linii de teste, adică mai mult decât oricare dintre cele trei proiecte;
- 1 397 de linii de SQL în `sql/` (Anexa A);
- 15 tag-uri, `etapa-00` … `etapa-14`, fiecare cu documentul Word al etapei.

## 14.8 Capcane frecvente

> [!WARNING]
> **Atenție**
>
> - **Manualul scris o dată și uitat**: capturile vechi și meniurile redenumite îl fac să încurce. Se actualizează odată cu aplicația.
> - **Versiunea schimbată doar într-un loc**: în `Directory.Build.props`, dar nu și în `CHANGELOG.md` (sau invers).
> - **Pachetul făcut de mână**, „doar de data asta”: exact atunci se uită testele.
> - **Copierea întregului folder publicat** în pachet: ajung în el fișiere locale, eventual cu parole.
> - **Un pachet livrat fără tag**: peste un an, nimeni nu mai știe din ce cod a fost construit.
> - **Cunoștințe care există doar în capul autorului**: o setare făcută o dată pe server, un pas „știut”. Tot ce trebuie pentru a porni proiectul se scrie în `README.md`.

## 14.9 Testează

1. Rulați testele: `powershell -ExecutionPolicy Bypass -File tests/ruleaza.ps1` (237 de teste). Cele noi sunt în `DeliveryTests`.
2. Creați pachetul: `powershell -ExecutionPolicy Bypass -File scripts/livrare.ps1`. Dezarhivați-l într-un folder nou, modificați `appsettings.json` pentru baza voastră de lucru (portul 1523) și porniți aplicația.
3. Schimbați versiunea din `Directory.Build.props` în 1.0.1, fără să modificați `CHANGELOG.md`, și rulați scriptul de livrare. Ce mesaj primiți? Readuceți versiunea la 1.0.0.
4. Urmăriți manualul (Anexa B) pas cu pas, ca un bibliotecar care vede aplicația prima dată. Notați ce nu este clar.
5. Parcurgeți lista de predare din secțiunea 14.6 pentru proiectul vostru.

## 14.10 Lucrează singur

Aceasta este ultima lucrare: nu există `etapa-15` cu care să comparați. Alegeți o extindere, implementați-o pe o ramură proprie, cu teste, și livrați-o ca versiunea 1.1.0, cu intrarea ei în `CHANGELOG.md`:
- **rezervările**: o fereastră care rezervă o carte fără exemplare disponibile, prin procedura `rezerva` din `pkg_biblioteca`;
- **schimbarea parolei** de către utilizatorul autentificat și resetarea ei de către administrator;
- **rolurile verificate și în baza de date**: câte un cont Oracle pentru fiecare rol, cu drepturi diferite (limita discutată în Lucrarea 12);
- **imprimarea fișei cititorului** (`PrintDocument`, desenat cu GDI+ ca graficul din Lucrarea 10).

Comparați soluția cu a colegilor: cine a ales același subiect?

## 14.11 Verificați-vă înțelegerea

> [!NOTE]
> **Verificați-vă înțelegerea**
>
> 1. De ce nu ține loc de istoric al versiunilor `git log`?
> 2. Ce versiune urmează după 1.0.0 dacă adăugați rezervările? Dar dacă doar corectați un mesaj greșit?
> 3. De ce scriptul de livrare numește fișierele unul câte unul în loc să arhiveze tot folderul publicat?
> 4. De ce un test care verifică documentația (figurile, capitolele) este util, deși nu verifică aplicația?
> 5. Un coleg vă trimite proiectul lui. Care sunt primele trei fișiere pe care le deschideți?

<details>
<summary>Răspunsuri</summary>

**1.** `git log` are fiecare pas mic, scris pentru programatori, cu mesaje ca „redenumesc o variabilă”. Istoricul versiunilor spune, pe scurt și pentru utilizatori, ce s-a schimbat între două versiuni livrate.

**2.** Rezervările sunt o funcție nouă, compatibilă cu ce exista: 1.1.0. Corectarea unui mesaj este o corectură: 1.0.1.

**3.** În folderul publicat poate ajunge orice fișier copiat la compilare, de exemplu `appsettings.Local.json`, cu parolele voastre. Fișierele numite explicit sunt singurele care pleacă.

**4.** Documentația se strică la fel ca un cod netestat: o captură ștearsă, un capitol uitat. Testul găsește greșeala imediat, nu cititorul, peste o lună.

**5.** `README.md` (cum se pornește), `PLAN.md` (ce s-a decis și de ce) și `CHANGELOG.md` (ce versiune este și ce conține).

</details>

## 14.12 Ce s-a schimbat

```powershell
git diff --stat etapa-13 etapa-14
```

Etapa adaugă:
- manualul utilizatorului (`docs/anexa-b-manual-utilizare.md`) și capturile lui (`docs/img/b-*.png`);
- istoricul versiunilor (`CHANGELOG.md`);
- scriptul de livrare (`scripts/livrare.ps1`) și instrucțiunile din pachet (`scripts/livrare/CITESTE.txt`);
- testele `DeliveryTests`;
- secțiunea despre livrare din `README.md` și decizia 19 din `PLAN.md`.

Codul aplicației nu se schimbă.
