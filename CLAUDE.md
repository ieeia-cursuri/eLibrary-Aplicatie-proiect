# Aplicația desktop eLibrary – reguli specifice proiectului

Citește întâi `../CLAUDE.md` (regulile comune) și `PLAN.md` (etapele și deciziile).

## Proiectul
- Repo: `ieeia-cursuri/eLibrary-Aplicatie-proiect` (public). Folder local: `D:\ieeia-cursuri\eLibrary-Aplicatie-proiect`.
- Aplicația desktop a bibliotecii: C# 14, .NET 10, Windows Forms, ODP.NET, Oracle Database 21c XE.
- Îndrumarul nu are model Word propriu: textul îl scriem noi, în `docs/`; stilurile vin din modelul proiectului eLibrary DB (PLAN.md, decizia 4).
- Etapa `etapa-NN` = Lucrarea N; `etapa-00` = Introducerea + baza de date (Anexa A).
- Proiect independent de eLibrary DB: baza este în `sql/` și se creează prin initdb la prima pornire a containerului.

## Structura
- `ELibrary.slnx` – soluția; `src/ELibrary.Core` (modelul, fără dependențe), `src/ELibrary.Data` (ODP.NET), `src/ELibrary.App` (Windows Forms), `tests/ELibrary.Tests` (xUnit).
- `sql/NN_*.sql` – baza aplicației (Anexa A); `docker/` – contul echipei și initdb.
- `docs/NN-*.md` – lecțiile; `docs/anexa-*.md` – anexele; `docs/img/` – figurile și capturile.
- `scripts/` – generatorul Word și instrumentul de capturi (`scripts/Capturi`).

## Comenzi
- Baza de lucru: `docker compose up -d` (container `elib-app-db`, port 127.0.0.1:1523).
- Aplicația: `dotnet run --project src/ELibrary.App`.
- Teste: `powershell -ExecutionPolicy Bypass -File tests/ruleaza.ps1` (Docker pornit). Baza de test: `elib-app-test`, port 127.0.0.1:1524. `-FaraBaza` rulează doar testele unitare.
- Word: `powershell -ExecutionPolicy Bypass -File scripts/genereaza-word.ps1` → `word/eLibrary-Aplicatie-proiect.docx`.
- Release: `gh release create etapa-NN word/eLibrary-Aplicatie-proiect.docx --title "Etapa N: <titlu>" --notes-file docs/NN-<subiect>.md`.

## Convenții
- Identificatorii C# în engleză (`Book`, `Reader`, `Loan`); comentariile și textele interfeței în română. Numele din baza de date rămân cele din eLibrary DB (`carti`, `cititori`).
- Formularele au fișier `*.Designer.cs` scris în stilul generat de Visual Studio, ca să se poată deschide în designer.
- Lecțiile: casete GitHub `[!NOTE]`/`[!WARNING]`/`[!TIP]`/`[!IMPORTANT]`; tipul exact îl dă titlul îngroșat de pe primul rând (ca în eLibrary DB).
- Concepte: `## N.k Titlu`, apoi `### Teorie`, `### În proiect`, `### Rezultat`. Răspunsurile la întrebări sunt în `<details>`.
- Rezultatele și capturile din lecții provin din rulări reale (capturile: `scripts/Capturi`, pe baza de test).
- `<!-- include cale -->` într-un fișier `.md` inserează fișierul în Word (filtrul `scripts/word.lua`).
- Testele de integrare (au nevoie de Oracle) folosesc `[DbFact]`/`[DbTheory]` și colecția `"Baza"`; sunt sărite dacă lipsește variabila `ELIB_ConnectionStrings__Biblioteca` (o setează `tests/ruleaza.ps1`).
- După fiecare etapă: cuprinsul din README, bifa din PLAN.md și catalogul `../_catalog/profile/README.md`.
