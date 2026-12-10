# Anexa B – Manualul utilizatorului

Manualul se adresează bibliotecarilor care folosesc eLibrary 1.0.0. Nu presupune cunoștințe de programare. Capturile sunt făcute pe baza de test a proiectului.

## B.1 Instalarea

Aplicația se livrează ca arhivă `eLibrary-1.0.0-win-x64.zip` (Lucrarea 14). Arhiva conține:
- `ELibrary.App.exe`, aplicația. Nu are nevoie de .NET instalat;
- `appsettings.json`, adresa bazei de date;
- `CITESTE.txt`, pașii de instalare;
- `CHANGELOG.md`, istoricul versiunilor.

Pașii:
1. Dezarhivați arhiva într-un folder, de exemplu `C:\eLibrary`.
2. Deschideți `appsettings.json` în Notepad și scrieți adresa serverului Oracle al bibliotecii în locul lui `localhost:1523`. Datele le primiți de la administratorul bazei de date.
3. Porniți `ELibrary.App.exe`. Opțional: clic dreapta → **Afișare mai multe opțiuni → Trimitere către → Desktop** creează o scurtătură.

Calculatorul are nevoie de Windows 10 sau 11, pe 64 de biți.

## B.2 Autentificarea

La pornire, aplicația cere numele de utilizator și parola primite de la administrator.

![Fereastra de autentificare](img/b-autentificare.png)

- Dacă numele sau parola sunt greșite, mesajul nu spune care dintre ele. Verificați Caps Lock: fereastra vă avertizează când este activat.
- După 5 încercări greșite la rând, contul se blochează. Deblocarea o face administratorul.

## B.3 Fereastra principală

![Fereastra principală](img/b-principala.png)

Meniurile:

| Meniul | Comanda | Tastele |
|---|---|---|
| **Catalog** | Caută cărți... | Ctrl+F |
| **Cititori** | Lista cititorilor... | Ctrl+L |
| **Împrumuturi** | Împrumuturi în curs... | Ctrl+I |
| **Rapoarte** | Activitatea lunară... (doar administratorii) | Ctrl+R |
| **Ajutor** | Despre conexiune..., Jurnalul aplicației..., Despre eLibrary... | |
| **Fișier** | Ieșire | Alt+F4 |

Bara de jos arată conexiunea la baza de date, numărul de cărți din catalog, utilizatorul autentificat cu rolul lui și versiunea aplicației. Dacă bara scrie „Neconectat” cu roșu, baza de date nu răspunde: anunțați administratorul.

Ferestrele de lucru (catalogul, cititorii, împrumuturile) se pot ține deschise în același timp. A doua comandă pentru aceeași fereastră o aduce în față, nu deschide alta.

## B.4 Catalogul

![Catalogul, cu exemplarele cărții selectate](img/b-catalog.png)

- Scrieți în **Caută** o parte din titlu sau din numele unui autor. Lista se actualizează în timp ce scrieți; diacriticele nu contează („morometii” găsește „Moromeții”).
- **Domeniu** restrânge lista la un domeniu.
- Clic pe o carte: în partea de jos apar exemplarele ei, cu starea, raftul și dacă sunt disponibile.
- **Carte nouă...** (doar administratorii) adaugă o carte, cu autorii și exemplarele cumpărate:

![Adăugarea unei cărți](img/b-carte-noua.png)

Autorii se aleg din lista din stânga cu butonul **→**, iar ordinea lor (cea de pe copertă) se schimbă cu **↑** și **↓**. Câmpurile greșite sunt marcate înainte de salvare. Cartea și exemplarele ei se salvează împreună: dacă ceva nu merge, nu se salvează nimic.

## B.5 Cititorii

![Lista cititorilor](img/b-cititori.png)

- **Caută după nume** filtrează lista. **Arată și cititorii inactivi** adaugă cititorii care nu mai pot împrumuta (cu gri).
- **Adaugă...** și **Modifică...** (sau dublu clic pe un rând) deschid formularul cititorului. Adresa de email trebuie să fie unică.
- **Șterge** (doar administratorii) șterge un cititor fără împrumuturi. Un cititor care are împrumuturi în istoric nu se poate șterge: în locul ștergerii, debifați **Activ** în formularul lui.
- **Fișa...** deschide fișa cititorului:

![Fișa cititorului](img/b-fisa-cititor.png)

Fișa arată regulile categoriei lui (câte cărți, câte zile, penalitatea pe zi), calificativul, împrumuturile în curs și dacă mai poate împrumuta. Tabul **Împrumuturi** are tot istoricul; cele returnate cu întârziere sunt cu roșu. Tabul **Penalități** are penalitățile; **Încasează...** înregistrează plata unei penalități.

## B.6 Împrumuturile

![Împrumuturile în curs](img/b-imprumuturi.png)

Lista are toate împrumuturile nereturnate; cele restante sunt cu roșu, iar coloana **Zile întârziere** arată cu cât au depășit scadența.

- **Împrumută...** deschide fereastra unui împrumut nou. Scrieți codul de inventar al exemplarului (de pe etichetă) și alegeți cititorul. Fereastra spune imediat dacă cititorul poate împrumuta:

![Un împrumut nou](img/b-imprumut-nou.png)

- **Returnează** înregistrează returnarea împrumutului selectat. La o returnare întârziată, penalitatea se calculează singură și apare în fișa cititorului.
- **Prelungește 7 zile** mută scadența. Un împrumut restant nu se mai prelungește.

Regulile bibliotecii (numărul maxim de cărți, cititorii cu penalități neplătite, exemplarele casate) sunt verificate de baza de date. Când un împrumut este refuzat, mesajul spune de ce.

## B.7 Rapoartele

Doar pentru administratori: **Rapoarte → Activitatea lunară...**

![Raportul lunar](img/b-rapoarte.png)

Alegeți perioada și seria afișată în grafic (împrumuturi, cititori diferiți, returnări întârziate, penalități emise sau încasate). Tabelul de dedesubt are toate cifrele pe fiecare lună. **Salvează CSV...** salvează tabelul într-un fișier care se deschide în Excel.

## B.8 Când ceva nu merge

- **„Neconectat” în bara de jos** sau un mesaj că serverul nu răspunde: baza de date este oprită sau rețeaua nu merge. Anunțați administratorul. Apoi verificați conexiunea din **Ajutor → Despre conexiune...**.
- **Fereastra „A apărut o eroare neprevăzută”**: este o greșeală în aplicație. Alegeți **Continuă lucrul** și verificați dacă ultima operație s-a salvat. Trimiteți administratorului fișierul jurnalului: linkul din fereastră deschide folderul, cu fișierul selectat.
- **Jurnalul aplicației** (**Ajutor → Jurnalul aplicației...**) are câte un fișier pe zi, cu operațiile și erorile. Fișierele mai vechi de 30 de zile se șterg singure. Jurnalul nu conține parole.
