# Istoricul versiunilor

Toate schimbările importante ale aplicației eLibrary, de la cea mai nouă la cea mai veche.
Formatul urmează [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), iar versiunile respectă
[versionarea semantică](https://semver.org/) (`MAJOR.MINOR.PATCH`, Lucrarea 13).

## [Nepublicat]

Schimbările de după ultima versiune livrată; intră în versiunea următoare.

### Corectat

- Pe Linux, o conexiune refuzată (ORA-50232) apărea ca „Eroare Oracle” în loc de mesajul „Serverul nu răspunde”. Testele de pe GitHub Actions picau din acest motiv de la `etapa-03`.

## [1.0.0] - 2026-12-10

Prima versiune livrată bibliotecii.

### Adăugat

- Autentificarea bibliotecarilor, cu parole păstrate ca hash PBKDF2, și două roluri: bibliotecar și administrator (Lucrarea 12).
- Catalogul: căutare după titlu sau autor (fără diacritice), filtrul pe domenii și exemplarele fiecărei cărți (Lucrarea 5).
- Adăugarea unei cărți noi cu autorii și exemplarele ei, într-o singură tranzacție (Lucrarea 8).
- Cititorii: listă, adăugare, modificare, ștergere și validarea datelor (Lucrarea 6).
- Fișa cititorului: istoricul împrumuturilor, penalitățile și încasarea lor (Lucrarea 9).
- Împrumuturi, returnări și prelungiri prin pachetul PL/SQL `pkg_biblioteca` (Lucrarea 7).
- Raportul lunar al activității, cu grafic și export CSV (Lucrarea 10).
- Interfață care nu îngheață: citirile din catalog și din rapoarte sunt asincrone (Lucrarea 11).
- Jurnalul aplicației, fereastra pentru erorile neprevăzute și publicarea ca un singur fișier executabil (Lucrarea 13).

### Corectat

- Salvarea raportului lunar într-un folder fără drept de scriere închidea fereastra cu o eroare neprevăzută; acum arată un mesaj (Lucrarea 13).
