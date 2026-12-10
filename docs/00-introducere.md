# Introducere: aplicația desktop eLibrary

> [!IMPORTANT]
> **Obiectivele lucrării**
>
> - aflați ce aplicație construim și ce știe să facă la final;
> - înțelegeți arhitectura pe straturi a aplicației și rolul fiecărui proiect din soluție;
> - porniți baza de date Oracle a aplicației într-un container Docker;
> - învățați cum lucrați cu etapele proiectului și cu testele automate.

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

Exercițiul „Lucrează singur” de la sfârșitul fiecărei lecții cere lucrarea următoare: porniți de la `etapa-NN`, implementați, apoi verificați cu testele din `etapa-(NN+1)` și comparați cu `git diff`.

## 0.8 Testele automate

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

## 0.9 Planul lucrărilor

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

## 0.10 Testează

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

## 0.11 Lucrează singur

Pregătiți-vă calculatorul pentru Lucrarea 1: instalați **.NET 10 SDK** și **Visual Studio 2026 Community** (cu sarcina *.NET desktop development*) sau **VS Code** cu extensia *C# Dev Kit*. Verificați instalarea cu `dotnet --info`. Apoi, pornind de la `etapa-00`, creați soluția `ELibrary.slnx` cu un proiect Windows Forms `src/ELibrary.App` și un proiect de teste `tests/ELibrary.Tests`. Verificați cu testele din `etapa-01`.

## 0.12 Verificați-vă înțelegerea

> [!NOTE]
> **Verificați-vă înțelegerea**
>
> 1. De ce proiectul de teste nu depinde de proiectul Windows Forms?
> 2. Ce se întâmplă cu baza de lucru dacă rulați `docker compose down`? Dar `docker compose down -v`?
> 3. De ce regulile de împrumut sunt în pachetul PL/SQL, și nu în codul C#?
> 4. De ce testele folosesc alt container decât baza de lucru?

<details>
<summary>Răspunsuri</summary>

**1.** Ca testele să poată rula pe orice sistem (și pe serverele Linux ale GitHub). Logica testabilă stă în `Core` și `Data`, care nu depind de Windows.

**2.** `down` oprește și șterge containerul, dar datele rămân în volumul `elib-app-data`; la următorul `up` baza revine cu datele ei. `down -v` șterge și volumul: la următorul `up` baza se creează din nou din `sql/`.

**3.** Regulile din baza de date se aplică oricărui program care o folosește (mai multe calculatoare, alte aplicații, scripturi). Aplicația doar apelează procedurile și afișează mesajele.

**4.** Testele modifică date și pornesc de la o bază curată. Un container separat, fără volum, nu atinge datele voastre de lucru și dă mereu același punct de plecare.

</details>

## 0.13 Ce s-a schimbat

Este prima etapă: repository-ul conține baza de date (`sql/`, `docker/`, `docker-compose.yml`), testele bazei (`tests/`), lecția de față și Anexa A (`docs/`), generatorul documentului Word (`scripts/`) și documentul generat (`word/`).
