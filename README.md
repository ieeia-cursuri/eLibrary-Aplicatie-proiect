# Aplicația desktop eLibrary

**Îndrumar de laborator în 14 lucrări: gestiunea unei biblioteci în C# și Windows Forms, cu Oracle.**
Construim pas cu pas aplicația desktop a bibliotecii universitare: catalogul, cititorii, împrumuturile și returnările, fișa cititorului, rapoartele cu grafice și autentificarea. Aplicația este scrisă în **C# 14 / .NET 10** cu **Windows Forms** și lucrează cu o bază **Oracle Database 21c XE** prin **ODP.NET**.

Fiecare lucrare are o etapă, adică un tag `etapa-NN`. Un tag conține proiectul exact în starea de la sfârșitul lucrării. Pentru fiecare etapă găsești:

- **lecția**, cu teoria și partea practică puse în paralel (`docs/NN-*.md`);
- **codul** aplicației (`src/`) și **testele** automate (`tests/`);
- **documentul Word** al îndrumarului, atașat release-ului.

Baza de date vine din proiectul [eLibrary-DataBase-proiect](https://github.com/ieeia-cursuri/eLibrary-DataBase-proiect), dar repository-ul de față este independent: baza se creează singură, din `sql/` (Anexa A).
Toate cursurile: [github.com/ieeia-cursuri](https://github.com/ieeia-cursuri)

📖 **Citește cursul online:** [ieeia-cursuri.github.io/eLibrary-Aplicatie-proiect](https://ieeia-cursuri.github.io/eLibrary-Aplicatie-proiect/) (lecțiile, cu căutare).

## Cuprinsul etapelor

| Etapa | Lucrarea | Lecția | Stare |
|----|----|----|----|
| `etapa-00` | Introducere: aplicația, arhitectura și baza de date | [00-introducere](docs/00-introducere.md) · [Anexa A](docs/anexa-a-baza-de-date.md) | publicată |
| `etapa-01` | Mediul de lucru: .NET, soluția și prima fereastră | [01-mediul-de-lucru](docs/01-mediul-de-lucru.md) | publicată |
| `etapa-02` | Modelul domeniului în C#: clase, validare, teste unitare | [02-modelul-domeniului](docs/02-modelul-domeniului.md) | publicată |
| `etapa-03` | Conectarea la Oracle cu ODP.NET și fișierul de configurare | [03-conectarea-la-oracle](docs/03-conectarea-la-oracle.md) | publicată |
| `etapa-04` | Citirea datelor: comenzi, parametri, depozite | [04-citirea-datelor](docs/04-citirea-datelor.md) | publicată |
| `etapa-05` | Fereastra catalogului: DataGridView, căutare și filtre | [05-fereastra-catalogului](docs/05-fereastra-catalogului.md) | publicată |
| `etapa-06` | Gestiunea cititorilor: formulare de editare și validare | [06-gestiunea-cititorilor](docs/06-gestiunea-cititorilor.md) | publicată |
| `etapa-07` | Împrumuturi și returnări prin pachetul PL/SQL | [07-imprumuturi](docs/07-imprumuturi.md) | publicată |
| `etapa-08` | Tranzacții: o carte nouă, cu autori și exemplare | [08-tranzactii](docs/08-tranzactii.md) | publicată |
| `etapa-09` | Fișa cititorului: master–detaliu și penalități | [09-fisa-cititorului](docs/09-fisa-cititorului.md) | publicată |
| `etapa-10` | Rapoarte și grafice desenate cu GDI+ | [10-rapoarte](docs/10-rapoarte.md) | publicată |
| `etapa-11` | Programare asincronă: o interfață care nu îngheață | [11-programare-asincrona](docs/11-programare-asincrona.md) | publicată |
| `etapa-12` | Autentificare și roluri | [12-autentificare](docs/12-autentificare.md) | publicată |
| `etapa-13` | Livrarea aplicației: jurnal, erori, publicare | [13-livrare](docs/13-livrare.md) | publicată |
| `etapa-14` | Predarea proiectului | [14-predarea-proiectului](docs/14-predarea-proiectului.md) · [Anexa B](docs/anexa-b-manual-utilizare.md) | publicată |

## Ce trebuie instalat

| Program | Pentru ce | Când |
|----|----|----|
| [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) | compilarea și rularea aplicației | Lucrarea 1 |
| [Visual Studio 2026 Community](https://visualstudio.microsoft.com/) (sarcina *.NET desktop development*) sau VS Code cu C# Dev Kit | editorul și designerul de ferestre | Lucrarea 1 |
| [Docker Desktop](https://www.docker.com/products/docker-desktop/) | baza de date Oracle (și testele automate) | Lucrarea 0 |
| [Git](https://git-scm.com/downloads) | descărcarea etapelor | opțional |
| [pandoc](https://pandoc.org/installing.html) | doar pentru a regenera documentul Word | opțional |

Aplicația Windows Forms rulează pe **Windows**. Testele automate rulează și pe Linux sau macOS.

## Pornirea rapidă

```powershell
docker compose up -d                          # baza de date (prima data: cateva minute)
dotnet run --project src/ELibrary.App         # aplicatia (de la etapa-01)
powershell -ExecutionPolicy Bypass -File tests/ruleaza.ps1     # testele
```

De la `etapa-12`, aplicația cere autentificarea. Conturile de laborator sunt în `sql/04_utilizatori.sql` și au toate parola `Biblioteca2026`: `laura.avram` (administrator), `sorin.toma` și `carmen.neagu` (bibliotecari). O bază creată înainte de `etapa-12` primește conturile după ce rulați o dată `sql/04_utilizatori.sql` (SQL Developer, F5).

De la `etapa-13`, aplicația scrie un jurnal în `%LOCALAPPDATA%\eLibrary\jurnal` (meniul **Ajutor → Jurnalul aplicației...**) și se poate publica ca un singur fișier executabil, care merge fără .NET instalat:

```powershell
dotnet publish src/ELibrary.App -p:PublishProfile=win-x64   # rezultatul: publish\win-x64
```

De la `etapa-14`, pachetul de livrare (testele, publicarea și arhiva `publish\eLibrary-<versiune>-win-x64.zip`) se creează cu un singur script. Manualul utilizatorului este Anexa B, iar istoricul versiunilor este în [`CHANGELOG.md`](CHANGELOG.md):

```powershell
powershell -ExecutionPolicy Bypass -File scripts/livrare.ps1
```

## Cum folosești o etapă

```powershell
git clone https://github.com/ieeia-cursuri/eLibrary-Aplicatie-proiect
cd eLibrary-Aplicatie-proiect
git switch --detach etapa-00          # proiectul la sfarsitul etapei alese
```

Fără Git: pagina [Releases](https://github.com/ieeia-cursuri/eLibrary-Aplicatie-proiect/releases) → etapa dorită → *Source code (zip)* și documentul Word.

Vrei să rezolvi singur lucrarea următoare și să compari apoi cu soluția?

```powershell
git switch -c incercarea-mea etapa-00   # pornesti de la etapa 0
git diff etapa-01                       # la final, compari cu solutia
```

## Documentul Word

`word/eLibrary-Aplicatie-proiect.docx` se generează din lecții (nu se editează de mână):

```powershell
powershell -ExecutionPolicy Bypass -File scripts/genereaza-word.ps1
```

## Site-ul cursului

Lecțiile se pot citi și ca site: **[ieeia-cursuri.github.io/eLibrary-Aplicatie-proiect](https://ieeia-cursuri.github.io/eLibrary-Aplicatie-proiect/)**. Site-ul are meniu cu lucrările, căutare și, sub titlul fiecărei lecții, butoanele etapei: codul (zip), documentul Word, fișierele de pe GitHub și diferențele față de etapa anterioară. Arată conținutul ultimei etape (`main`); codul unei etape anume îl iei de la tag-ul ei.

Site-ul se reconstruiește automat la fiecare push pe `main` (`.github/workflows/site.yml`), cu [MkDocs](https://www.mkdocs.org/) și tema Material, din aceleași fișiere `docs/*.md` ca documentul Word. Ca să-l vezi local înainte de publicare (opțional, cere Python 3):

```powershell
pip install -r scripts/site-requirements.txt
mkdocs serve        # apoi deschizi http://127.0.0.1:8000/eLibrary-Aplicatie-proiect/
```
