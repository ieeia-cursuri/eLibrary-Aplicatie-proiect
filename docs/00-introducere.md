# Introducere: aplicația desktop eLibrary

> [!IMPORTANT]
> **Obiectivele lucrării**
>
> - aflați ce aplicație construim și ce știe să facă la final;
> - înțelegeți arhitectura pe straturi a aplicației și rolul fiecărui proiect din soluție;
> - porniți baza de date Oracle a aplicației într-un container Docker;
> - învățați cum lucrați cu etapele proiectului și cu testele automate;
> - lucrați pe o ramură proprie, vă salvați munca cu commit-uri și pe GitHub și o comparați cu soluția etapei.

## 0.1 Obiectivul etapei

În acest îndrumar construim, în 14 lucrări, **aplicația desktop a bibliotecii universitare**: o aplicație Windows Forms, scrisă în C#, prin care bibliotecarul caută în catalog, înscrie cititori, înregistrează împrumuturi și returnări, vede fișa unui cititor și urmărește rapoarte. Etapa 0 pregătește terenul: repository-ul, baza de date (Anexa A), testele automate și documentul Word.

## 0.2 Ce trebuie să știi dinainte

> [!NOTE]
> **Înainte de a începe**
>
> Aveți nevoie de **Docker Desktop** pornit (baza de date) și, din Lucrarea 1, de **.NET 10 SDK** și de un editor (Visual Studio 2026 sau VS Code). Lista completă este în [README](../README.md#ce-trebuie-instalat).

Îndrumarul presupune că știți:

- **SQL și PL/SQL** la nivelul proiectului [eLibrary DB](https://github.com/ieeia-cursuri/eLibrary-DataBase-proiect): `SELECT` cu joncțiuni, `INSERT`/`UPDATE`, tranzacții, vederi, proceduri și pachete. Baza aplicației este chiar baza construită acolo.
- **C#** la nivelul unui curs de programare orientată pe obiecte: clase, proprietăți, liste, excepții. Lucrarea 2 recapitulează ce folosim.

Rezultatele de mai jos au fost obținute pe 10.12.2026. Împrumuturile în curs din baza de date sunt datate relativ la ziua curentă, deci unele valori (restanțele, zilele de întârziere) pot diferi la altă dată.

## 0.3 Ce construim

### Teorie

O **aplicație desktop** rulează pe calculatorul utilizatorului, într-o fereastră proprie, și lucrează direct cu baza de date din rețea. Este arhitectura clasică **client–server**: aplicația (clientul) trimite comenzi SQL serverului de baze de date și afișează rezultatele. Spre deosebire de o aplicație web, nu există un server intermediar: fiecare calculator are o copie a aplicației, iar regulile comune stau în baza de date.

**Windows Forms** este biblioteca .NET pentru ferestre Windows: formulare (`Form`) pe care așezăm controale (`Button`, `TextBox`, `DataGridView`...), iar codul nostru răspunde la **evenimente** (clic, tastă apăsată, selecție schimbată). Este simplă, stabilă și are un designer vizual în Visual Studio.

### În proiect

La sfârșitul îndrumarului, aplicația eLibrary are:

| Fereastra | Ce face | Lucrarea |
|----|----|----|
| fereastra principală | meniul aplicației, bara de stare cu conexiunea | 1, 3 |
| catalogul | caută cărți după titlu, autor sau domeniu; arată exemplarele disponibile | 4, 5 |
| cititorii | listă, adăugare, modificare, ștergere, cu validare | 6 |
| împrumut / returnare | prin procedurile pachetului `pkg_biblioteca`, cu mesajele de eroare ale bibliotecii | 7 |
| carte nouă | cartea, autorii și exemplarele, într-o singură tranzacție | 8 |
| fișa cititorului | datele, împrumuturile în curs, istoricul, penalitățile, calificativul | 9 |
| rapoarte | raportul lunar și un grafic desenat de noi | 10 |
| autentificarea | conturile bibliotecarilor și rolurile lor | 12 |

Lucrarea 11 face aplicația receptivă (operațiile lungi nu mai blochează fereastra), iar Lucrarea 13 o pregătește pentru livrare (jurnal, tratarea erorilor, publicare într-un singur fișier).

### Rezultat

Primele ferestre apar în Lucrarea 1. În lecții, fiecare fereastră nouă este însoțită de o captură reală, făcută pe baza de test.

## 0.4 Arhitectura pe straturi

### Teorie

O aplicație cu bază de date se împarte de obicei în **straturi** (*layers*), fiecare cu o singură responsabilitate:

- **stratul de prezentare** (*presentation*): ferestrele, controalele și reacția la acțiunile utilizatorului;
- **stratul de acces la date** (*data access*): conexiunea la baza de date, comenzile SQL, transformarea liniilor în obiecte;
- **modelul domeniului** (*domain model*): clasele care descriu lumea aplicației (carte, exemplar, cititor, împrumut) și regulile simple de validare.

Un strat folosește doar straturile de sub el. Astfel, schimbările rămân locale: dacă schimbăm o fereastră, nu atingem SQL-ul; dacă schimbăm o interogare, nu atingem fereastra. Iar modelul, care nu depinde de nimic, se poate testa ușor.

### În proiect

În .NET, o aplicație este o **soluție** (*solution*, fișierul `ELibrary.slnx`) formată din mai multe **proiecte** (fișiere `.csproj`). Fiecare strat este un proiect separat, iar dependențele dintre straturi devin **referințe între proiecte**:

| Proiect | Tip | Stratul | Depinde de |
|----|----|----|----|
| `src/ELibrary.Core` | bibliotecă de clase | modelul domeniului | – |
| `src/ELibrary.Data` | bibliotecă de clase | accesul la date (ODP.NET) | Core |
| `src/ELibrary.App` | aplicație Windows Forms | prezentarea | Core, Data |
| `tests/ELibrary.Tests` | proiect de teste xUnit | – | Core, Data |

Proiectele apar treptat: `App` și `Tests` în Lucrarea 1, `Core` în Lucrarea 2, `Data` în Lucrarea 3.

### Rezultat

![Arhitectura aplicației eLibrary](img/arhitectura.png)

*Figura 0.1: Arhitectura aplicației: proiectele soluției și baza de date*

Proiectul de teste nu depinde de `ELibrary.App`: testele verifică modelul și accesul la date, deci rulează și pe calculatoare fără Windows (de exemplu pe serverele GitHub).

## 0.5 Baza de date a aplicației

### Teorie

Aplicația are nevoie de o bază Oracle cu tabelele, datele și procedurile bibliotecii. Ca să nu instalăm Oracle pe fiecare calculator, folosim un **container Docker**: imaginea `gvenzl/oracle-xe:21-slim` conține un Oracle Database 21c XE gata instalat. Fișierul `docker-compose.yml` descrie containerul: imaginea, portul, volumul în care se păstrează datele și scripturile de inițializare (*initdb*), rulate o singură dată, la prima pornire.

### În proiect

Repository-ul este **independent** de proiectul eLibrary DB: baza aplicației este în folderul `sql/` și se creează singură. Scripturile sunt explicate în [Anexa A](anexa-a-baza-de-date.md):

| Script | Conținut |
|----|----|
| `sql/01_schema.sql` | cele 12 tabele, cu constrângerile și indecșii (Anexa A din eLibrary DB) |
| `sql/02_date.sql` | datele de lucru (Anexa B din eLibrary DB) |
| `sql/03_obiecte.sql` | vederile, funcția, procedura, triggerele și pachetul `pkg_biblioteca` (lucrările 10–13 din eLibrary DB) |

Containerul se numește `elib-app-db` și ascultă pe portul local **1523**. Portul 1521 este de obicei ocupat de un Oracle instalat local, iar 1522 de baza proiectului eLibrary DB, deci cele două baze pot rula în paralel. Contul este același: `bib_6403_1`, cu parola `Bib6403_1`.

```powershell
docker compose up -d        # prima pornire: descarca imaginea (~2,6 GB) si creeaza baza
docker compose ps           # starea containerului: (healthy) = gata de lucru
docker compose logs -f db   # mesajele serverului (Ctrl+C pentru iesire)
```

### Rezultat

La prima pornire, jurnalul containerului arată scripturile rulate, apoi mesajul de final:

```text
Rulez /sql/01_schema.sql
Rulez /sql/02_date.sql
Rulez /sql/03_obiecte.sql
DATABASE IS READY TO USE!
```

Obiectele din schema `bib_6403_1`, numărate cu o interogare pe `user_objects`:

| OBJECT_TYPE | NR |
|---|---|
| FUNCTION | 1 |
| INDEX | 32 |
| PACKAGE | 1 |
| PACKAGE BODY | 1 |
| PROCEDURE | 1 |
| SEQUENCE | 12 |
| TABLE | 13 |
| TRIGGER | 2 |
| VIEW | 4 |

Cele 12 secvențe sunt create automat de Oracle pentru coloanele `GENERATED ... AS IDENTITY`. A 13-a tabelă este jurnalul `istoric_stare_exemplare`.

> [!TIP]
> **Sfat**
>
> Ați terminat proiectul eLibrary DB și vreți să folosiți baza voastră (portul 1522)? Rulați în ea `sql/03_obiecte.sql`, apoi schimbați portul în fișierul de configurare al aplicației (Lucrarea 3). Aplicația are nevoie de vederi și de corpul pachetului `pkg_biblioteca`, care în eLibrary DB este în soluțiile lucrării 12.

## 0.6 Regulile bibliotecii stau în baza de date

### Teorie

Regulile unei aplicații (*business rules*) pot fi scrise în cod C# sau în baza de date (constrângeri, triggere, proceduri). Când mai multe programe folosesc aceeași bază, de exemplu mai multe calculatoare cu aplicația desktop, un site și scripturi de import, regulile din baza de date se aplică tuturor, iar cele din C# doar programului care le conține. De aceea, regulile esențiale ale bibliotecii stau în baza de date, iar aplicația le **apelează** și **afișează** rezultatul lor.

### În proiect

Pachetul `pkg_biblioteca` (Lucrarea 12 din eLibrary DB) face toate operațiile cu împrumuturi și verifică regulile: exemplarul există și este disponibil, cititorul este activ, nu a depășit numărul maxim de împrumuturi și nu are penalități neplătite. O regulă încălcată produce o eroare cu cod propriu (`ORA-20201` … `ORA-20208`):

```sql
CREATE OR REPLACE PACKAGE pkg_biblioteca AS
  -- interogări
  FUNCTION nr_disponibile (p_pk_carte IN NUMBER) RETURN NUMBER;
  FUNCTION calificativ    (p_pk_cititor IN NUMBER) RETURN VARCHAR2;
  FUNCTION poate_imprumuta(p_pk_cititor IN NUMBER) RETURN VARCHAR2;   -- 'DA' sau motivul refuzului

  -- operații
  PROCEDURE imprumuta  (p_cod_inventar IN VARCHAR2, p_email IN VARCHAR2, p_pk_bibliotecar IN NUMBER);
  PROCEDURE returneaza (p_cod_inventar IN VARCHAR2);
  PROCEDURE prelungeste(p_cod_inventar IN VARCHAR2, p_zile IN NUMBER DEFAULT 7);
  PROCEDURE rezerva    (p_pk_carte IN NUMBER, p_email IN VARCHAR2);
END pkg_biblioteca;
/
```

Aplicația nu va repeta aceste verificări în C#. În Lucrarea 7 o vom învăța să apeleze procedurile și să transforme erorile `ORA-20xxx` în mesaje pentru bibliotecar.

### Rezultat

Funcția `poate_imprumuta` pentru trei cititori, apelată din SQL:

```sql
SELECT nume, prenume, pkg_biblioteca.poate_imprumuta(pk_cititor) AS raspuns
FROM   cititori
WHERE  nume IN ('Nistor', 'Rusu', 'Zaharia')
ORDER  BY nume;
```

| NUME | PRENUME | RASPUNS |
|---|---|---|
| Nistor | Diana | cititor inactiv |
| Rusu | Alexandru | are penalități neplătite |
| Zaharia | Paul | DA |

## 0.7 Etapele proiectului și Git

### Teorie

Proiectul este un repository **Git** public. Fiecare lucrare se termină cu un **tag** (`etapa-00`, `etapa-01`...), adică o etichetă fixă pe o versiune a codului. Un tag publicat nu se mai mută, deci etapa N arată mereu la fel. La fiecare tag, GitHub are un **release** cu codul (zip) și documentul Word al îndrumarului, generat din lecții.

### În proiect

Structura repository-ului (la sfârșitul îndrumarului):

```text
ELibrary.slnx          solutia .NET (din Lucrarea 1)
src/                   codul aplicatiei: ELibrary.Core, ELibrary.Data, ELibrary.App
tests/                 testele: ELibrary.Tests (xUnit), tests/db (SQL), ruleaza.ps1
sql/                   baza de date a aplicatiei (Anexa A)
docker/                contul echipei si scriptul de initializare a bazei
docker-compose.yml     containerul bazei de lucru (elib-app-db)
docs/                  lectiile (NN-*.md), anexele si figurile
scripts/               generatorul documentului Word si instrumentul de capturi
word/                  documentul Word generat
```

Comenzile cu care lucrați cu etapele:

```powershell
git clone https://github.com/ieeia-cursuri/eLibrary-Aplicatie-proiect
cd eLibrary-Aplicatie-proiect
git switch --detach etapa-03                 # codul de la sfarsitul Lucrarii 3
git switch -c incercarea-mea etapa-03        # o ramura proprie, pornind de la etapa 3
git diff --stat etapa-03 etapa-04            # ce fisiere s-au schimbat in Lucrarea 4
```

### Rezultat

Exercițiul „Lucrează singur” de la sfârșitul fiecărei lecții cere lucrarea următoare: porniți de la `etapa-NN`, implementați, apoi verificați cu testele din `etapa-(NN+1)` și comparați cu `git diff`. Dacă folosiți Git pentru prima dată, secțiunea următoare, 0.8, explică pe larg aceste comenzi și cum vă salvați munca.

## 0.8 Cum lucrați cu etapele și cum vă salvați munca

Dacă folosiți Git pentru prima dată, citiți această secțiune înainte de Lucrarea 1. Ea răspunde la trei întrebări: cum ajungeți la codul unei etape, cum scrieți cod propriu fără să-l pierdeți și cum vă comparați rezultatul cu soluția.

### Fără Git: citiți, descărcați, comparați

Puteți urma îndrumarul și fără să scrieți nicio comandă Git:

- **Lecțiile** se citesc direct pe GitHub, în folderul `docs/` al repository-ului [ieeia-cursuri/eLibrary-Aplicatie-proiect](https://github.com/ieeia-cursuri/eLibrary-Aplicatie-proiect), sau pe site-ul îndrumarului, https://ieeia-cursuri.github.io/eLibrary-Aplicatie-proiect/.
- **Codul unei etape** se descarcă din pagina **Releases** a repository-ului: alegeți etapa (de exemplu `etapa-05`), apoi **Source code (zip)**. În aceeași pagină găsiți și documentul Word al îndrumarului, așa cum era la acea etapă.
- **Diferențele dintre două etape** se văd în browser. De exemplu, tot ce s-a schimbat de la etapa 4 la etapa 5: https://github.com/ieeia-cursuri/eLibrary-Aplicatie-proiect/compare/etapa-04...etapa-05. Schimbați numerele din adresă pentru alte etape.
- **Pentru rulare** aveți nevoie de **Docker Desktop**, pentru baza de date (`docker compose up -d`, secțiunea 0.5), și, din Lucrarea 1, de **.NET 10 SDK**, pentru aplicație (`dotnet run --project src/ELibrary.App`). Aplicația este Windows Forms, deci fereastra ei pornește doar pe Windows.

Când vreți să scrieți cod propriu, Git devine util: vă păstrează fiecare variantă și vă arată exact prin ce diferă munca voastră de soluție.

### Patru noțiuni: commit, tag, ramură, HEAD

#### Teorie

- **Commit** – o „fotografie” a tuturor fișierelor proiectului la un moment dat, cu un mesaj care spune ce s-a schimbat. Commit-urile se înșiră unul după altul și formează **istoricul**. Fiecare are un cod unic, de exemplu `ce59145`.
- **Tag** (etichetă) – un **semn de carte fix**, pus pe un commit. `etapa-05` arată mereu același commit: codul de la sfârșitul Lucrării 5. Tag-urile îndrumarului nu se mută niciodată.
- **Ramură** (*branch*) – un **semn de carte care avansează**. Când faceți un commit pe o ramură, ramura se mută singură pe commit-ul nou. Ramura principală a îndrumarului se numește `main` și conține ultima versiune.
- **HEAD** – înseamnă **„tu ești aici”**: commit-ul ale cărui fișiere le vedeți acum în folder. De obicei, HEAD arată spre o ramură și, prin ea, spre ultimul ei commit.

#### În proiect

Istoricul îndrumarului, simplificat. Fiecare `o` este un commit:

```text
  etapa-00   etapa-03   etapa-04   etapa-05          etapa-14
     |          |          |          |                 |
     o-- ... ---o----------o----------o---- ... --------o  <- main  <- HEAD
```

Fiecare tag arată spre commit-ul de la sfârșitul unei lucrări. `main` arată spre ultimul commit. După `git clone`, HEAD arată spre `main`, deci în folder vedeți ultima versiune a îndrumarului.

#### Rezultat

`git log --oneline --decorate` afișează istoricul, cu tag-urile și ramurile fiecărui commit. De exemplu, două etape:

```text
ce59145 (tag: etapa-04) Etapa 4: Citirea datelor: comenzi, parametri, depozite
9df4584 (tag: etapa-03) Etapa 3: Conectarea la Oracle cu ODP.NET și fișierul de configurare
```

### Starea „detached HEAD” și ramura proprie

#### Teorie

`git checkout etapa-04` (sau `git switch --detach etapa-04`, ca în secțiunea 0.7) mută HEAD pe commit-ul etichetat `etapa-04`, iar fișierele din folder devin cele de la sfârșitul Lucrării 4. Un tag nu avansează, deci HEAD nu mai stă pe o ramură, ci direct pe un commit. Git numește această stare **detached HEAD** („HEAD desprins”):

```text
  etapa-00   etapa-03   etapa-04   etapa-05          etapa-14
     |          |          |          |                 |
     o-- ... ---o----------o----------o---- ... --------o  <- main
                           ^
                          HEAD
```

Ca să priviți codul unei etape, starea aceasta e perfectă. Problema apare dacă scrieți cod și faceți commit-uri în ea. Commit-urile noi (`A`, `B`) pornesc din `etapa-04`, dar **nicio ramură nu le ține minte**: doar HEAD arată spre ele.

```text
                       etapa-04
                           |
     o-- ... ---o----------o----------o---- ... --------o  <- main
                            \
                             A----B  <- HEAD  (nicio ramură nu le ține minte)
```

După `git switch main`, HEAD pleacă spre `main`, iar `A` și `B` rămân fără niciun nume. Nu le mai vedeți în `git log`, iar Git le șterge singur după o vreme. Git vă avertizează, dar avertismentul se trece ușor cu vederea.

#### În proiect

Soluția este să creați o ramură proprie chiar de la început, într-un singur pas:

```powershell
git switch -c lucrul-meu etapa-04
```

`switch -c` (*create*) creează ramura `lucrul-meu` pe commit-ul `etapa-04` și vă mută pe ea. Fișierele din folder sunt cele de la sfârșitul Lucrării 4, ca după `checkout`, dar acum lucrați pe o ramură. Fiecare commit nou o face să avanseze:

```text
                       etapa-04
                           |
     o-- ... ---o----------o----------o---- ... --------o  <- main
                            \
                             A----B  <- lucrul-meu  <- HEAD
```

> [!TIP]
> **De reținut**
>
> Tag-ul e pentru privit, ramura e pentru lucrat.

#### Rezultat

Mesajul afișat de `git checkout etapa-04` (Git 2.51), în care Git însuși recomandă `git switch -c`:

```text
Note: switching to 'etapa-04'.

You are in 'detached HEAD' state. You can look around, make experimental
changes and commit them, and you can discard any commits you make in this
state without impacting any branches by switching back to a branch.

If you want to create a new branch to retain commits you create, you may
do so (now or later) by using -c with the switch command. Example:

  git switch -c <new-branch-name>
...
HEAD is now at ce59145 Etapa 4: Citirea datelor: comenzi, parametri, depozite
```

Avertismentul care apare dacă ați făcut totuși un commit în starea *detached HEAD* și plecați spre `main`:

```text
Warning: you are leaving 1 commit behind, not connected to
any of your branches:

  ba12d0d Incercarea mea

If you want to keep it by creating a new branch, this may be a good time
to do so with:

 git branch <new-branch-name> ba12d0d
```

Dacă vedeți acest mesaj, munca nu e încă pierdută: rulați imediat comanda propusă, cu un nume de ramură (`git branch salvare ba12d0d`, cu codul din mesajul vostru). Iar cu ramura creată de la început:

```text
PS> git switch -c lucrul-meu etapa-04
Switched to a new branch 'lucrul-meu'
```

### Cum vă salvați munca: trei niveluri

#### Teorie

Munca voastră poate fi salvată în trei locuri, fiecare mai sigur decât cel dinainte:

| Nivel | Ce faceți | Unde ajunge munca | Vă apără de |
|---|---|---|---|
| 1. Fișierul | **Ctrl+S** în editor | pe disc | închiderea editorului |
| 2. Istoricul local | `git add` + `git commit` | în istoricul Git din folderul proiectului | o modificare greșită: vă întoarceți la orice commit |
| 3. Copia online | `git push` | pe GitHub, în contul vostru | pierderea sau schimbarea calculatorului |

#### În proiect

**Nivelul 2: commit-ul.** Trei comenzi, pe ramura voastră:

```powershell
git status
git add .
git commit -m "Etapa 5: rezumatul catalogului"
```

- `git status` arată ce s-a schimbat de la ultimul commit: fișierele modificate și fișierele noi (*untracked*, pe care Git nu le urmărește încă).
- `git add .` pregătește toate schimbările din folderul curent (punctul) pentru commit.
- `git commit -m "..."` face „fotografia”, cu un mesaj scurt despre ce ați lucrat.

> [!TIP]
> **Sfat**
>
> Faceți commit-uri dese, ca niște puncte de salvare dintr-un joc. De fiecare dată când ceva merge (un test trece, o fereastră se deschide), faceți un commit. Dacă după aceea stricați ceva, vă întoarceți la ultimul punct bun.

**Nivelul 3: copia online.** Repository-ul îndrumarului este complet: toate etapele sunt deja publicate. De aceea, după `git clone` aveți pe calculator **tot proiectul**: istoricul, toate etapele și toate tag-urile. Nu mai aveți nevoie de repository-ul îndrumarului ca să lucrați. Pentru o copie de siguranță online, vă faceți **propriul repository** pe GitHub și lucrați în el complet independent. Poate fi **public** sau **privat**; privat înseamnă că rezolvările voastre nu sunt vizibile pentru alții.

1. Pe GitHub (un cont gratuit e suficient): **New repository** (butonul **+** din dreapta sus) → un nume, de exemplu `elibrary` → **Public** sau **Private** → **nu** bifați *Add a README*: repository-ul trebuie să fie gol → **Create repository**.
2. În folderul proiectului de pe calculator:

```powershell
git remote set-url origin https://github.com/numele-vostru/elibrary.git
git push -u origin --all
git push origin --tags
```

`numele-vostru` este numele contului vostru de GitHub, iar `elibrary` numele ales pentru repository.

- `git remote set-url origin ...` schimbă adresa lui `origin` (adresa de la care ați clonat): până acum era repository-ul îndrumarului, de acum este repository-ul vostru.
- `git push -u origin --all` trimite toate ramurile (`main` și ramurile voastre, de exemplu `lucrul-meu`). `-u` (*upstream*) ține minte legătura dintre fiecare ramură și copia ei online; după aceea, un simplu `git push` e suficient.
- `git push origin --tags` trimite tag-urile, adică etapele (`etapa-00` … `etapa-14`). Astfel, și repository-ul vostru online are toate etapele, pentru comparații.

La primul push, Git vă cere să vă autentificați pe GitHub, într-o fereastră a browserului.

**Rutina zilnică**, după ce ați lucrat:

```powershell
git add .
git commit -m "ce am lucrat azi"
git push
```

> [!NOTE]
> **Copia online este doar o copie de siguranță**
>
> Puteți lucra și fără ea: după `git clone`, totul există deja pe calculatorul vostru (etapele, soluțiile, istoricul). Copia online vă apără doar de pierderea sau schimbarea calculatorului.

#### Rezultat

`git status` după ce ați modificat `src/ELibrary.Core/Models/Copy.cs` și ați creat două clase noi în `src/ELibrary.Core/`:

```text
On branch lucrul-meu
Changes not staged for commit:
  (use "git add <file>..." to update what will be committed)
  (use "git restore <file>..." to discard changes in working directory)
	modified:   src/ELibrary.Core/Models/Copy.cs

Untracked files:
  (use "git add <file>..." to include in what will be committed)
	src/ELibrary.Core/CatalogSummary.cs
	src/ELibrary.Core/RomanianText.cs

no changes added to commit (use "git add" and/or "git commit -a")
```

Commit-ul:

```text
[lucrul-meu 74347b1] Etapa 5: rezumatul catalogului
 3 files changed, 37 insertions(+)
 create mode 100644 src/ELibrary.Core/CatalogSummary.cs
 create mode 100644 src/ELibrary.Core/RomanianText.cs
```

La primul `git push -u origin --all`, Git confirmă legătura pentru fiecare ramură:

```text
branch 'lucrul-meu' set up to track 'origin/lucrul-meu'.
branch 'main' set up to track 'origin/main'.
```

Iar `git push origin --tags` trimite cele 15 etape:

```text
 * [new tag]         etapa-00 -> etapa-00
 * [new tag]         etapa-01 -> etapa-01
...
 * [new tag]         etapa-14 -> etapa-14
```

> [!TIP]
> **Sfat: dacă profesorul publică o corectură**
>
> Repository-ul vostru nu mai este legat de cel al îndrumarului. Ca să primiți o corectură, adăugați adresa îndrumarului cu numele `curs` și aduceți noutățile:
>
> ```powershell
> git remote add curs https://github.com/ieeia-cursuri/eLibrary-Aplicatie-proiect.git
> git fetch curs --tags
> ```
>
> Prima comandă se dă o singură dată. Corecturile ajung în `curs/main`: le vedeți cu `git log --oneline main..curs/main`, iar `git switch main`, apoi `git merge curs/main` le aduc în ramura voastră `main`.

### Comparați-vă cu soluția

#### În proiect

Soluția unei lucrări este tag-ul ei: ați pornit de la `etapa-04` și ați scris singuri Lucrarea 5, deci vă comparați cu `etapa-05`:

```powershell
git diff etapa-05
git diff --stat etapa-05 -- src tests/ELibrary.Tests
```

- `git diff etapa-05` arată, rând cu rând, prin ce diferă fișierele voastre de soluția Lucrării 5. Rândurile cu `-` sunt în soluție și lipsesc la voi; rândurile cu `+` sunt la voi și nu sunt în soluție. Ieșirea lungă se parcurge cu săgețile; ieșiți cu tasta `q`.
- Diferă și lecțiile, testele SQL și documentul Word, pentru că ele vin odată cu etapa. Ca să vedeți doar codul, puneți după `--` folderele care vă interesează. `--stat` afișează doar lista fișierelor și numărul de rânduri diferite.

Ca să vă mutați între versiuni, schimbați ramura:

```powershell
git switch main
git switch lucrul-meu
```

`git switch main` aduce în folder ultima versiune a îndrumarului, iar `git switch lucrul-meu` vă întoarce la munca voastră. Faceți întâi commit: cu modificări nesalvate în Git, schimbarea ramurii se oprește cu eroarea `Your local changes to the following files would be overwritten by checkout`.

#### Rezultat

`git diff --stat etapa-05 -- src tests/ELibrary.Tests`, după ce ați scris clasele din `ELibrary.Core`, dar nu și fereastra catalogului și testele ei:

```text
 src/ELibrary.App/AppCulture.cs                   |  21 --
 src/ELibrary.App/CatalogForm.Designer.cs         | 381 -----------------------
 src/ELibrary.App/CatalogForm.cs                  | 143 ---------
 src/ELibrary.App/MainForm.Designer.cs            |  21 +-
 src/ELibrary.App/MainForm.cs                     |  23 --
 src/ELibrary.App/Program.cs                      |   3 -
 tests/ELibrary.Tests/Core/CatalogSummaryTests.cs |  59 ----
 7 files changed, 1 insertion(+), 650 deletions(-)
```

Fișierele voastre din `src/ELibrary.Core` nu apar în listă: sunt identice cu soluția. Mai aveți de scris fereastra catalogului (`CatalogForm`), legătura ei cu meniul și testele.

### Varianta fără linie de comandă

Aceiași pași se pot face și cu butoane:

- **GitHub Desktop** (https://desktop.github.com): *Clone repository*, *Current branch → New branch*, *Commit to lucrul-meu*, apoi *Push origin*. Adresa lui `origin` se schimbă și din *Repository → Repository settings → Remote*, cu adresa repository-ului vostru.
- **Visual Studio 2026**: fereastra **Git Changes** (meniul *View → Git Changes*) are lista fișierelor modificate, câmpul pentru mesaj, butonul **Commit All** și butonul **Push** (trimite commit-urile în repository-ul vostru, adică în `origin`, după ce i-ați schimbat adresa). Ramura curentă apare în colțul din dreapta jos; un clic pe ea vă lasă să creați o ramură sau să schimbați ramura.
- **Panoul Source Control din VS Code** (iconița cu ramificații din bara din stânga): lista fișierelor modificate, butonul **+** (echivalentul lui `git add`), câmpul pentru mesaj și butonul **Commit**, apoi **Sync Changes** (trimite commit-urile noi în repository-ul vostru, ca `git push`). Pentru o ramură nouă, încă netrimisă, butonul se numește **Publish Branch**. Numele ramurii apare în colțul din stânga jos; un clic pe el vă lasă să creați o ramură sau să schimbați ramura.

> [!NOTE]
> **Unde rulați comenzile git**
>
> Pe Windows, comenzile `git` din această secțiune merg la fel în PowerShell și în **Git Bash**, terminalul instalat odată cu Git (clic dreapta în folder → *Open Git Bash here*). Restul comenzilor din îndrumar sunt scrise pentru PowerShell.

## 0.9 Testele automate

### Teorie

Un **test automat** este un program care verifică alt program: pregătește o situație, execută codul și compară rezultatul cu cel așteptat. Testele rulează în câteva secunde și semnalează imediat o modificare care strică ceva deja funcțional (*regresie*). Vom scrie două feluri de teste:

- **teste unitare** (*unit tests*): verifică o clasă izolată, fără bază de date; sunt foarte rapide;
- **teste de integrare** (*integration tests*): verifică lucrul cu o bază de date reală.

### În proiect

Scriptul `tests/ruleaza.ps1` rulează toate testele proiectului:

1. pornește un **server Oracle separat**, numai pentru teste (`elib-app-test`, portul 1524), fără volum, deci gol la fiecare rulare; baza voastră de lucru nu este atinsă;
2. creează baza din `sql/` și rulează verificările SQL din `tests/db/`;
3. din Lucrarea 1, compilează soluția și rulează testele .NET (`dotnet test`);
4. oprește și șterge serverul de test.

Același script rulează automat pe GitHub, la fiecare publicare (GitHub Actions, fișierul `.github/workflows/teste.yml`).

### Rezultat

```powershell
powershell -ExecutionPolicy Bypass -File tests/ruleaza.ps1
```

```text
Pornesc serverul de test (elib-app-test, portul 1524)...
Fisierul docker-compose.yml:
  [OK]   docker-compose.yml este valid
Baza aplicatiei (sql/):
  [OK]   sql/01_schema.sql
  [OK]   sql/02_date.sql
  [OK]   sql/03_obiecte.sql
Verificarile bazei (tests/db/):
  [OK]   tests/db/00_baza.sql
TOATE TESTELE AU TRECUT.
```

Verificarea [tests/db/00_baza.sql](../tests/db/00_baza.sql) numără liniile din cele 12 tabele și verifică dacă obiectele din `03_obiecte.sql` există, sunt valide și răspund.

## 0.10 Planul lucrărilor

| Lucrarea | Tema | Ce adaugă în aplicație |
|----|----|----|
| 1 | Mediul de lucru | soluția, fereastra principală cu meniul, primul test |
| 2 | Modelul domeniului în C# | clasele `Book`, `Copy`, `Reader`, `Loan`, validarea, testele unitare |
| 3 | Conectarea la Oracle | ODP.NET, `appsettings.json`, fereastra „Despre conexiune” |
| 4 | Citirea datelor | comenzi SQL cu parametri, depozitele (*repositories*), protecția la SQL injection |
| 5 | Fereastra catalogului | `DataGridView`, `BindingSource`, căutare și filtre |
| 6 | Gestiunea cititorilor | formular de editare, `ErrorProvider`, `INSERT ... RETURNING` |
| 7 | Împrumuturi și returnări | apelul procedurilor PL/SQL, traducerea erorilor `ORA-20xxx` |
| 8 | Tranzacții | o carte nouă, cu autori și exemplare, într-o singură tranzacție |
| 9 | Fișa cititorului | ferestre master–detaliu, penalități, calificativ |
| 10 | Rapoarte și grafice | raportul lunar, grafic desenat cu GDI+, export CSV |
| 11 | Programare asincronă | `async`/`await`, anulare, interfață receptivă |
| 12 | Autentificare și roluri | conturi cu parole derivate (PBKDF2), meniuri după rol |
| 13 | Livrarea aplicației | jurnal, tratarea globală a erorilor, `dotnet publish` |
| 14 | Predarea proiectului | lista de verificare, extensii propuse, evaluare |

## 0.11 Testează

1. Porniți baza de lucru și așteptați starea `(healthy)`:

   ```powershell
   docker compose up -d
   docker compose ps
   ```

2. Conectați-vă cu SQL Developer (sau cu extensia Oracle din VS Code) la `localhost`, portul `1523`, serviciul `XEPDB1`, utilizatorul `bib_6403_1`, parola `Bib6403_1`, și rulați `SELECT * FROM v_catalog;`.
3. Rulați testele:

   ```powershell
   powershell -ExecutionPolicy Bypass -File tests/ruleaza.ps1
   ```

## 0.12 Lucrează singur

Pregătiți-vă calculatorul pentru Lucrarea 1: instalați **.NET 10 SDK** și **Visual Studio 2026 Community** (cu sarcina *.NET desktop development*) sau **VS Code** cu extensia *C# Dev Kit*. Verificați instalarea cu `dotnet --info`. Apoi, pornind de la `etapa-00`, creați soluția `ELibrary.slnx` cu un proiect Windows Forms `src/ELibrary.App` și un proiect de teste `tests/ELibrary.Tests`. Verificați cu testele din `etapa-01`.

## 0.13 Verificați-vă înțelegerea

> [!NOTE]
> **Verificați-vă înțelegerea**
>
> 1. De ce proiectul de teste nu depinde de proiectul Windows Forms?
> 2. Ce se întâmplă cu baza de lucru dacă rulați `docker compose down`? Dar `docker compose down -v`?
> 3. De ce regulile de împrumut sunt în pachetul PL/SQL, și nu în codul C#?
> 4. De ce testele folosesc alt container decât baza de lucru?
> 5. Ce diferență este între tag-ul `etapa-05` și o ramură? De ce lucrați pe ramura `lucrul-meu` și nu direct după `git checkout etapa-05`?

<details>
<summary>Răspunsuri</summary>

**1.** Ca testele să poată rula pe orice sistem (și pe serverele Linux ale GitHub). Logica testabilă stă în `Core` și `Data`, care nu depind de Windows.

**2.** `down` oprește și șterge containerul, dar datele rămân în volumul `elib-app-data`; la următorul `up` baza revine cu datele ei. `down -v` șterge și volumul: la următorul `up` baza se creează din nou din `sql/`.

**3.** Regulile din baza de date se aplică oricărui program care o folosește (mai multe calculatoare, alte aplicații, scripturi). Aplicația doar apelează procedurile și afișează mesajele.

**4.** Testele modifică date și pornesc de la o bază curată. Un container separat, fără volum, nu atinge datele voastre de lucru și dă mereu același punct de plecare.

**5.** Tag-ul este un semn de carte fix: arată mereu commit-ul de la sfârșitul Lucrării 5. Ramura avansează la fiecare commit. După `git checkout etapa-05` sunteți în starea *detached HEAD*: commit-urile făcute acolo nu sunt ținute minte de nicio ramură și se pot pierde când schimbați ramura. Pe `lucrul-meu`, fiecare commit rămâne în istoric (tag-ul e pentru privit, ramura e pentru lucrat).

</details>

## 0.14 Ce s-a schimbat

Este prima etapă: repository-ul conține baza de date (`sql/`, `docker/`, `docker-compose.yml`), testele bazei (`tests/`), lecția de față și Anexa A (`docs/`), generatorul documentului Word (`scripts/`) și documentul generat (`word/`).
