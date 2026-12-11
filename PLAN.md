# Planul proiectului „Aplicația desktop eLibrary”

Aplicația desktop a bibliotecii, pereche cu proiectul de baze de date eLibrary DB.
Etapa `etapa-NN` corespunde Lucrării N. `etapa-00` este Introducerea, împreună cu baza de date.

## Etapele

- [x] `etapa-00` – Introducere: scheletul repo-ului, baza de date (Anexa A), rulatorul de teste, generatorul Word
- [x] `etapa-01` – Mediul de lucru: .NET, soluția și prima fereastră
- [x] `etapa-02` – Modelul domeniului în C#: clase, validare, teste unitare
- [x] `etapa-03` – Conectarea la Oracle cu ODP.NET și fișierul de configurare
- [x] `etapa-04` – Citirea datelor: comenzi, parametri, depozite
- [x] `etapa-05` – Fereastra catalogului: DataGridView, căutare și filtre
- [x] `etapa-06` – Gestiunea cititorilor: formulare de editare și validare
- [x] `etapa-07` – Împrumuturi și returnări prin pachetul PL/SQL
- [x] `etapa-08` – Tranzacții: o carte nouă, cu autori și exemplare
- [x] `etapa-09` – Fișa cititorului: master–detaliu și penalități
- [x] `etapa-10` – Rapoarte și grafice desenate cu GDI+
- [x] `etapa-11` – Programare asincronă: o interfață care nu îngheață
- [x] `etapa-12` – Autentificare și roluri
- [x] `etapa-13` – Livrarea aplicației: jurnal, erori, publicare
- [x] `etapa-14` – Predarea proiectului

## Decizii (2026-12-10)

1. **Numele repo-ului:** `ieeia-cursuri/eLibrary-Aplicatie-proiect`, la fel ca folderul local.
2. **Tehnologia:** aplicație desktop **C# Windows Forms** (cerința titularului), nu aplicație web. Planul inițial (NestJS, React, TypeORM) a fost abandonat.
3. **Proiect independent de eLibrary DB.** Repo-ul conține de la `etapa-00` baza aplicației în `sql/`:
   - `01_schema.sql` și `02_date.sql` sunt copiile anexelor A și B din eLibrary DB;
   - `03_obiecte.sql` adună obiectele din lucrările 10–13 folosite de aplicație: vederile `v_catalog`, `v_imprumuturi_curente`, `v_situatie_cititori`, `v_raport_lunar`, funcția `calificativ_cititor`, procedura `prelungeste_imprumut`, triggerele `trg_imprumuturi_bi` și `trg_exemplare_stare_au` (cu tabela `istoric_stare_exemplare`) și pachetul `pkg_biblioteca` cu corpul din soluțiile 12.10–12.12.

   `docker-compose.yml` pornește containerul `elib-app-db` (port local **1523**; 1522 rămâne pentru baza din eLibrary DB). La prima pornire, initdb creează contul și rulează scripturile. Contul este același ca în eLibrary DB (`bib_6403_1`), deci aplicația poate folosi și baza din acel proiect, după ce rulăm acolo `03_obiecte.sql`. **Anexa A** (`docs/anexa-a-baza-de-date.md`) explică baza și include scripturile (`<!-- include -->`).
4. **Word:** nu există un model Word pentru aplicație. Folosim copia modelului eLibrary DB (`model/eLibrary-Aplicatie-proiect.docx`): aceleași stiluri, casete și pagina de gardă. Scriptul schimbă textele de pe pagina de gardă (`scripts/word.lua`) și antetul („Aplicația desktop eLibrary · Îndrumar de laborator”). Filtrul colorează și codul C#.
5. **Structura soluției:** `ELibrary.slnx` (formatul nou de soluție din .NET 10) cu patru proiecte:
   - `src/ELibrary.Core` (`net10.0`): modelul și regulile fără dependențe;
   - `src/ELibrary.Data` (`net10.0`): accesul la Oracle;
   - `src/ELibrary.App` (`net10.0-windows`): Windows Forms;
   - `tests/ELibrary.Tests` (`net10.0`): xUnit.

   Testele nu depind de proiectul Windows: rulează și pe Linux (GitHub Actions).
6. **Versiunile** (decembrie 2026):
   - .NET 10 (LTS, SDK 10.0.400) cu C# 14. .NET 11 a apărut, dar este o versiune cu suport scurt (STS);
   - `Oracle.ManagedDataAccess.Core` 23.26.401;
   - `Microsoft.Extensions.Configuration.Json` și `.EnvironmentVariables` 10.0.16;
   - `xunit.v3` 4.0.4, pe **Microsoft Testing Platform**. În .NET 10, `dotnet test` cu xUnit v3 cere opțiunea din `global.json` (`"test": { "runner": "Microsoft.Testing.Platform" }`); fără ea, comanda refuză să ruleze (VSTest). De aceea nu folosim `Microsoft.NET.Test.Sdk` și `xunit.runner.visualstudio`, iar comanda este `dotnet test --solution ELibrary.slnx`.
7. **Testele:** un singur script, `tests/ruleaza.ps1`, care merge în Windows PowerShell 5.1 și în PowerShell 7 (Linux, GitHub Actions). Pașii:
   - pornește containerul de test `elib-app-test` (fără volum, port `127.0.0.1:1524`);
   - creează baza din `sql/` și rulează verificările `tests/db/*.sql`;
   - rulează `dotnet test` pe soluție, cu șirul de conexiune al bazei de test în variabila `ELIB_ConnectionStrings__Biblioteca`.

   `-FaraBaza` rulează doar testele unitare. Pe GitHub Actions (Ubuntu), aplicația Windows Forms se compilează cu `EnableWindowsTargeting`.
8. **Denumirile:** identificatorii C# sunt în engleză (`Book`, `Copy`, `Reader`, `Loan`), conform regulii comune. Comentariile și textele interfeței sunt în română. Tabelele și coloanele păstrează numele din eLibrary DB.
9. **Formularele** au fișiere `*.Designer.cs` scrise în stilul generat de Visual Studio. Studentul le poate deschide în designer și le poate compara cu ce generează el.
10. **Capturile de ecran** din lecții sunt reale. Le produce `scripts/Capturi` (proiect separat, în afara soluției), care deschide ferestrele aplicației pe baza de test și le salvează cu `DrawToBitmap`. Rezultatele obținute pe 10.12.2026: datele relative (împrumuturile în curs) se schimbă odată cu data curentă.
11. **Regulile bibliotecii rămân în baza de date:** aplicația face împrumuturile, returnările, prelungirile și rezervările numai prin `pkg_biblioteca` și traduce erorile `ORA-20xxx` în mesaje. Nu dublează regulile în C#.
12. **Exercițiile „Lucrează singur”** cer etapa următoare, iar soluția este tag-ul următor (regula comună). De aceea nu există folder `solutii/`. Întrebările de verificare au răspunsurile în `<details>`.
13. **Parolele de laborator** sunt păstrate în repo, cu acordul titularului:
    - contul echipei: `bib_6403_1` / `Bib6403_1`;
    - `oracle` pentru SYS/SYSTEM în containere;
    - conturile aplicației din Lucrarea 12.
14. **Ritmul:** cap-coadă, cu commit, tag, push, release și catalog la fiecare etapă. Titularul verifică la final.
15. **Cultura aplicației** este fixată la `ro-RO` (`AppCulture`, Lucrarea 5): numerele, datele și ordonarea arată la fel pe orice calculator, indiferent de setările Windows. Ferestrele de lucru (catalogul, cititorii...) sunt nemodale și se deschid o singură dată (`MainForm.ShowSingle`); formularele de editare sunt modale.
16. **Asincronismul (Lucrarea 11):** citirile din ferestrele de căutare și răsfoire (catalog, rapoarte, fereastra principală, conexiunea) sunt asincrone și se pot anula (`LatestOperation`: ultima cerere câștigă). Variantele asincrone le înlocuiesc pe cele sincrone, ca să nu dublăm SQL-ul. `ELibrary.Data` folosește `ConfigureAwait(false)`; ferestrele nu. Formularele modale de editare și listele mici (cititori, împrumuturi) rămân sincrone.
17. **Autentificarea (Lucrarea 12):** tabela `utilizatori` (`sql/04_utilizatori.sql`), un cont pentru fiecare bibliotecar. Parola se păstrează ca `PBKDF2-SHA256$600000$sare$hash` (`PasswordHasher`, fără dependențe noi). Același mesaj și aceeași durată pentru utilizator inexistent, parolă greșită și cont inactiv; blocare după 5 încercări greșite (deblocarea: `UPDATE` în SQL). Două roluri, `BIBLIOTECAR` și `ADMINISTRATOR`; ferestrele întreabă de permisiuni (`Roles.Granted`), nu de roluri. Rolurile se verifică doar în aplicație (un singur cont Oracle); limita este explicată în lecție. Conturile de laborator au parola `Biblioteca2026` (decizia 13).
18. **Livrarea (Lucrarea 13):**
    - jurnal propriu (`FileLog` în `ELibrary.Core`, fără dependențe): un fișier pe zi în `%LOCALAPPDATA%\eLibrary\jurnal`, păstrat 30 de zile; alt folder cu `Jurnal:Folder`. Refuzurile `ORA-20xxx` sunt informații, celelalte erori tratate sunt avertismente cu stiva de apeluri; fără parole și fără emailuri;
    - plasa de siguranță (`ErrorHandling`: `ThreadException`, `UnhandledException`, `UnobservedTaskException`) și fereastra `ErrorForm`;
    - versiunea 1.0.0 și `DebugType embedded` în `Directory.Build.props` (stiva are numere de linie și în aplicația publicată);
    - publicarea prin profilul `win-x64.pubxml`: autonomă, un singur fișier comprimat (aproximativ 55 MB), cu `appsettings.json` lângă `.exe`. Folderul `publish/` nu se comite;
    - instrumentul de capturi scrie jurnalul în `logs/` din repo (ignorat), nu în profilul utilizatorului. Captura `13-eroare.png` arată greșeala reală din `ReportsForm.SaveCsv` (lipsea `UnauthorizedAccessException`), făcută înainte de corectură.
19. **Predarea (Lucrarea 14):** aplicația rămâne la versiunea 1.0.0; etapa adaugă doar documente și scriptul de livrare.
    - manualul utilizatorului este Anexa B (`docs/anexa-b-manual-utilizare.md`), cu capturi proprii (`docs/img/b-*.png`), refăcute pe aplicația finală;
    - `CHANGELOG.md` în formatul Keep a Changelog; prima versiune din el trebuie să fie cea din `Directory.Build.props` (test);
    - `scripts/livrare.ps1`: versiunea și istoricul → toate testele → `dotnet publish` → `publish/eLibrary-<versiune>-win-x64.zip`, cu fișierele numite explicit (fără `appsettings.Local.json`) și `scripts/livrare/CITESTE.txt`. Arhiva nu se comite și nu se atașează la release (release-urile au doar documentul Word, regula comună);
    - testele documentației (`DeliveryTests`): figurile există, lecțiile au capitolele obligatorii, manualul descrie fiecare meniu;
    - „Lucrează singur” din ultima lucrare propune extinderi (versiunea 1.1.0), fără un tag-soluție.
20. **Site-ul cursului (GitHub Pages, 11.12.2026, la cererea titularului):** lecțiile se publică și ca site, la `https://ieeia-cursuri.github.io/eLibrary-Aplicatie-proiect/`, cu **MkDocs + tema Material**, la fel ca în celelalte cursuri IEEIA (pilotul: `eStudent-DataBase-curs`, decizia 17). Fișierele: `mkdocs.yml`, `scripts/site_hooks.py` (același în toate cursurile), `scripts/site.css`, `scripts/site-requirements.txt` (versiunea fixată) și `.github/workflows/site.yml`. Lecțiile **nu se scriu altfel pentru site**: la construire, casetele GitHub devin casete MkDocs (cu numele din Word), `<details>` devine casetă pliabilă, legăturile spre fișierele din afara `docs/` duc la GitHub (`main`), iar sub titlul fiecărei lecții `NN-*.md` apar butoanele etapei (zip-ul tag-ului, release-ul cu Word-ul, fișierele tag-ului, `compare` cu etapa anterioară). Site-ul arată starea de pe `main` și se reconstruiește la fiecare push pe `main` cu `mkdocs build --strict`: o legătură sau o ancoră greșită oprește publicarea. Python e necesar doar acolo (sau local, opțional); studenții nu instalează nimic. Tag-urile publicate nu se schimbă.

## Corecturi și note

- Lucrarea 0 spune că proiectul de teste apare în Lucrarea 1, iar `Core` în Lucrarea 2: așa a rămas. Primele teste (Lucrarea 1) verifică structura soluției, pentru că încă nu există cod testabil în afara ferestrelor.
- La tag-urile `etapa-12` și `etapa-13`, cuprinsul din `README.md` nu are rândurile acestor etape (o scăpare la publicare). Rândurile apar de la `etapa-14`; lecțiile și documentul Word ale etapelor erau complete.
- Pe GitHub Actions (Linux), testele au picat la tag-urile `etapa-03` … `etapa-14` din cauza unui singur test, `ConnectionTests.WrongPort_GivesAClearMessage`. Pe Linux, ODP.NET raportează portul fără server cu `ORA-50232`, nu cu `ORA-12541`/`ORA-50201` ca pe Windows. Pe Windows, testele treceau. Corectura este pe `main`, după `etapa-14`: `DatabaseErrors` tratează și `ORA-50232` (testul `Describe_RefusedConnectionOnLinux`), iar `CHANGELOG.md` o trece la „Nepublicat”. Tag-urile publicate nu se mută. Decizia titularului (2026-12-10): corectura rămâne pe `main`, fără tag și fără o versiune nouă livrată.
- Lecția 0 (actualizare pe `main`, 11.12.2026, la cererea titularului): secțiunea nouă **0.8 „Cum lucrați cu etapele și cum vă salvați munca”** – Git pentru începători: îndrumarul fără Git (Releases, `compare`), commit/tag/ramură/HEAD, starea *detached HEAD* și `git switch -c lucrul-meu etapa-04`, salvarea pe trei niveluri (repository propriu: `git remote set-url origin`, `push --all`, `push --tags`; corecturile prin remote-ul `curs`; fork-ul din prima variantă a fost scos tot pe 11.12.2026), compararea cu soluția (`git diff etapa-05`), GitHub Desktop, Visual Studio și VS Code. Secțiunile următoare s-au renumerotat (0.9–0.14), iar trimiterile din lecțiile 1 și 3 la „secțiunea 0.8” (testele) au devenit „0.9”. Ieșirile provin din rulări reale, într-o copie temporară a repo-ului. Tag-urile publicate nu se schimbă: `etapa-00`…`etapa-14` au lecția fără această secțiune.
