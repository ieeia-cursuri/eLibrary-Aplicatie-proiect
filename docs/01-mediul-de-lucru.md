# Lucrarea 1. Mediul de lucru: .NET, soluția și prima fereastră

> [!IMPORTANT]
> **Obiectivele lucrării**
>
> - instalați și verificați .NET 10 SDK și editorul;
> - creați soluția `ELibrary.slnx` cu un proiect Windows Forms și un proiect de teste;
> - înțelegeți cum este construit un formular: clasa parțială, `InitializeComponent`, designerul;
> - răspundeți la evenimente: meniuri, închiderea ferestrei;
> - scrieți și rulați primele teste automate cu xUnit.

## 1.1 Obiectivul etapei

Construim scheletul aplicației: soluția .NET cu fereastra principală a bibliotecii (meniu, bară de stare) și proiectul de teste, cu primele teste care verifică structura soluției. La sfârșit, comanda `dotnet run` deschide aplicația, iar `dotnet test` rulează testele.

## 1.2 Ce trebuie să știi dinainte

> [!NOTE]
> **Înainte de a începe**
>
> Instalați [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) și un editor: **Visual Studio 2026 Community**, cu sarcina *.NET desktop development* (are designerul de ferestre), sau **VS Code** cu extensia *C# Dev Kit*. Porniți de la `etapa-00` (Lucrarea 0).

Din Lucrarea 0 folosim arhitectura pe straturi (secțiunea 0.4) și scriptul de teste (secțiunea 0.8).

## 1.3 .NET, SDK-ul și linia de comandă

### Teorie

**.NET** este platforma pe care rulează programele C#. Are două părți:

- **runtime-ul**, care execută programele compilate: `Microsoft.NETCore.App` pentru orice program și `Microsoft.WindowsDesktop.App` pentru ferestrele Windows (Windows Forms, WPF);
- **SDK-ul** (*Software Development Kit*), care compilează, testează și publică programele. Îl folosim prin comanda `dotnet`, din linia de comandă sau, indirect, din Visual Studio.

Codul C# se compilează într-un **assembly** (`.dll` sau `.exe`) cu cod intermediar, pe care runtime-ul îl transformă în cod mașină la execuție. **.NET 10** este versiunea cu suport lung (*LTS*, 3 ani) apărută în noiembrie 2025, cu limbajul **C# 14**.

### În proiect

Verificăm instalarea:

```powershell
dotnet --list-sdks
dotnet --list-runtimes
dotnet new list winforms     # sabloanele de proiecte Windows Forms
```

### Rezultat

```text
10.0.400 [C:\Program Files\dotnet\sdk]
Microsoft.NETCore.App 10.0.11 [C:\Program Files\dotnet\shared\Microsoft.NETCore.App]
Microsoft.WindowsDesktop.App 10.0.11 [C:\Program Files\dotnet\shared\Microsoft.WindowsDesktop.App]

Template Name                  Short Name          Language  Tags
-----------------------------  ------------------  --------  ---------------
Windows Forms App              winforms            [C#],VB   Common/WinForms
Windows Forms Class Library    winformslib         [C#],VB   Common/WinForms
Windows Forms Control Library  winformscontrollib  [C#],VB   Common/WinForms
```

Numerele exacte pot diferi: important este un SDK `10.0.x` și runtime-ul `WindowsDesktop.App 10.0.x`.

## 1.4 Soluția și proiectele

### Teorie

Un **proiect** (`.csproj`) descrie un singur assembly: fișierele sursă, tipul (bibliotecă, aplicație), platforma țintă (*target framework*) și dependențele. Este un fișier XML citit de **MSBuild**, motorul de compilare din .NET. O **soluție** grupează mai multe proiecte care se compilează împreună. .NET 10 folosește formatul nou de soluție, **`.slnx`**, un XML scurt și lizibil (vechiul `.sln` este încă acceptat).

Platforma țintă spune pe ce rulează assembly-ul: `net10.0` înseamnă orice sistem (Windows, Linux, macOS), iar `net10.0-windows` doar Windows, cu acces la bibliotecile de ferestre.

### În proiect

Am creat soluția și proiectele cu comenzile:

```powershell
dotnet new sln -n ELibrary                                    # creeaza ELibrary.slnx
dotnet new winforms -n ELibrary.App -o src/ELibrary.App       # aplicatia Windows Forms
dotnet sln ELibrary.slnx add src/ELibrary.App/ELibrary.App.csproj tests/ELibrary.Tests/ELibrary.Tests.csproj
```

Soluția rezultată, `ELibrary.slnx`:

```xml
<Solution>
  <Folder Name="/src/">
    <Project Path="src/ELibrary.App/ELibrary.App.csproj" />
  </Folder>
  <Folder Name="/tests/">
    <Project Path="tests/ELibrary.Tests/ELibrary.Tests.csproj" />
  </Folder>
</Solution>
```

Proiectul aplicației, `src/ELibrary.App/ELibrary.App.csproj`, este o aplicație cu ferestre (`WinExe`) pentru Windows:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net10.0-windows</TargetFramework>
    <UseWindowsForms>true</UseWindowsForms>
    <RootNamespace>ELibrary.App</RootNamespace>
  </PropertyGroup>

</Project>
```

Setările comune tuturor proiectelor stau într-un singur fișier, `Directory.Build.props`, în rădăcina repository-ului. MSBuild îl găsește automat, urcând din folderul fiecărui proiect:

```xml
<Project>
  <PropertyGroup>
    <!-- tipurile referinta nu pot fi null decat daca o spunem explicit (string?) -->
    <Nullable>enable</Nullable>
    <!-- using-urile uzuale (System, System.IO, System.Linq...) sunt implicite -->
    <ImplicitUsings>enable</ImplicitUsings>
    <!-- proiectele Windows se pot compila si pe Linux/macOS (GitHub Actions) -->
    <EnableWindowsTargeting>true</EnableWindowsTargeting>
    <Version>0.1.0</Version>
    <Company>Universitatea Tehnica Gheorghe Asachi din Iasi</Company>
    <Product>eLibrary</Product>
  </PropertyGroup>
</Project>
```

`Nullable` activează **tipurile referință care acceptă sau nu `null`**: o variabilă `string` nu ar trebui să fie niciodată `null`, iar una `string?` poate fi. Compilatorul avertizează când folosim o valoare posibil nulă fără verificare, deci prinde din timp o eroare foarte frecventă (`NullReferenceException`).

### Rezultat

```powershell
dotnet build ELibrary.slnx
```

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

Folderele `bin/` (assembly-urile compilate) și `obj/` (fișiere intermediare) apar în fiecare proiect. Nu intră în Git (`.gitignore`).

## 1.5 Formularul: cod scris de noi și cod generat de designer

### Teorie

Un **formular** (*form*) este o clasă derivată din `System.Windows.Forms.Form`. Conține **controale** (meniuri, etichete, butoane), fiecare cu proprietăți (text, poziție, mărime, culoare). În Visual Studio, formularul se construiește vizual, în **designer**, iar designerul scrie codul corespunzător în metoda `InitializeComponent`, din fișierul `NumeForm.Designer.cs`.

Clasa formularului este împărțită în două fișiere cu ajutorul cuvântului `partial`: **o clasă parțială** este o singură clasă scrisă în mai multe fișiere. Astfel codul generat (`MainForm.Designer.cs`) nu se amestecă cu codul nostru (`MainForm.cs`).

Așezarea controalelor se face cu proprietatea **`Dock`**, care lipește controlul de o margine a părintelui (`Top`, `Bottom`, `Fill`), sau cu **`Anchor`**, care păstrează distanța față de margini când fereastra se redimensionează.

### În proiect

Fereastra principală, `MainForm`, are un meniu (`MenuStrip`) cu **Fișier → Ieșire** și **Ajutor → Despre eLibrary...**, o bară de stare (`StatusStrip`) și două etichete. Un fragment din codul generat, [src/ELibrary.App/MainForm.Designer.cs](../src/ELibrary.App/MainForm.Designer.cs):

```csharp
private void InitializeComponent()
{
    menuStrip = new MenuStrip();
    fileMenu = new ToolStripMenuItem();
    exitMenuItem = new ToolStripMenuItem();
    // ...
    // 
    // exitMenuItem
    // 
    exitMenuItem.Name = "exitMenuItem";
    exitMenuItem.ShortcutKeys = Keys.Alt | Keys.F4;
    exitMenuItem.Size = new Size(180, 22);
    exitMenuItem.Text = "&Ieșire";
    exitMenuItem.Click += exitMenuItem_Click;
    // ...
    // 
    // titleLabel
    // 
    titleLabel.Dock = DockStyle.Top;
    titleLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
    titleLabel.Text = "Biblioteca universitară";
    // ...
    Controls.Add(subtitleLabel);
    Controls.Add(titleLabel);
    Controls.Add(statusStrip);
    Controls.Add(menuStrip);
    MainMenuStrip = menuStrip;
    Text = "eLibrary";
    FormClosing += MainForm_FormClosing;
}
```

Caracterul `&` din `"&Ieșire"` subliniază litera următoare: meniul se deschide și cu `Alt+F`, apoi `I`. Programul pornește din [src/ELibrary.App/Program.cs](../src/ELibrary.App/Program.cs):

```csharp
[STAThread]   // Windows Forms cere un fir de executie "single-threaded apartment"
static void Main()
{
    // setarile implicite ale aplicatiei: stiluri vizuale, scalarea pentru ecrane cu DPI mare,
    // fontul implicit (vezi https://aka.ms/applicationconfiguration)
    ApplicationConfiguration.Initialize();
    Application.Run(new MainForm());
}
```

`Application.Run` pornește **bucla de mesaje**: aplicația așteaptă evenimente (clic, tastă, redesenare) și le trimite controalelor, până se închide fereastra principală.

> [!TIP]
> **Sfat**
>
> În Visual Studio, dublu clic pe `MainForm.cs` deschide designerul. Modificați proprietățile din fereastra **Properties**, nu direct în `InitializeComponent`: designerul își rescrie metoda la fiecare salvare. Fișierele `*.Designer.cs` din proiect sunt scrise în același stil, deci se deschid în designer.

### Rezultat

```powershell
dotnet run --project src/ELibrary.App
```

![Fereastra principală a aplicației](img/01-fereastra-principala.png)

*Figura 1.1: Fereastra principală (MainForm): meniul, titlul și bara de stare*

## 1.6 Evenimente

### Teorie

O aplicație cu ferestre este **condusă de evenimente** (*event-driven*): nu are un drum fix de execuție, ci reacționează la acțiunile utilizatorului. Un **eveniment** (`Click`, `TextChanged`, `FormClosing`) este o listă de metode care vor fi apelate când se întâmplă ceva. Abonarea se face cu `+=`, iar metoda abonată se numește **handler**. Un handler primește două argumente: `sender`, obiectul care a produs evenimentul, și `e`, detaliile evenimentului (un obiect derivat din `EventArgs`).

### În proiect

Handlerele ferestrei principale, în [src/ELibrary.App/MainForm.cs](../src/ELibrary.App/MainForm.cs):

```csharp
// Fisier > Iesire: inchide fereastra principala, deci si aplicatia
private void exitMenuItem_Click(object sender, EventArgs e)
{
    Close();
}

// inainte de inchidere, cerem confirmarea utilizatorului
private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
{
    if (e.CloseReason == CloseReason.UserClosing &&
        MessageBox.Show(this, "Închideți aplicația?", "eLibrary",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
    {
        e.Cancel = true;   // anuleaza inchiderea
    }
}
```

`FormClosing` are loc **înainte** de închidere și poate fi anulat (`e.Cancel = true`). `CloseReason` spune de ce se închide fereastra: la închiderea Windows (`WindowsShutDown`) nu mai întrebăm nimic. Constructorul completează versiunea din bara de stare, citită din assembly (proprietatea `Version` din `Directory.Build.props`):

```csharp
public MainForm()
{
    InitializeComponent();
    versionLabel.Text = "versiunea " + Application.ProductVersion.Split('+')[0];
}
```

`Split('+')[0]` elimină sufixul pe care SDK-ul îl adaugă versiunii (identificatorul commit-ului Git, după `+`).

### Rezultat

Bara de stare arată `versiunea 0.1.0` (Figura 1.1). **Ajutor → Despre eLibrary...** deschide un mesaj, iar **Fișier → Ieșire**, `Alt+F4` sau butonul ✕ cer confirmarea închiderii.

## 1.7 Primele teste automate cu xUnit

### Teorie

**xUnit** este cea mai folosită bibliotecă de teste pentru .NET. Un test este o metodă publică marcată cu un atribut:

- **`[Fact]`** – un test fără parametri;
- **`[Theory]`** cu **`[InlineData(...)]`** – același test, rulat pentru mai multe seturi de date.

Testul verifică rezultatul cu metodele clasei **`Assert`** (`Equal`, `True`, `Contains`, `Throws`...). Dacă o verificare nu trece, testul eșuează cu un mesaj care arată valoarea așteptată și pe cea obținută.

Versiunea 3 a xUnit (`xunit.v3`) rulează pe **Microsoft Testing Platform** (MTP), noul motor de teste din .NET. În .NET 10, comanda `dotnet test` folosește MTP dacă fișierul `global.json` din rădăcină o cere:

```json
{
  "test": {
    "runner": "Microsoft.Testing.Platform"
  }
}
```

### În proiect

Proiectul de teste, [tests/ELibrary.Tests/ELibrary.Tests.csproj](../tests/ELibrary.Tests/ELibrary.Tests.csproj), țintește `net10.0`, deci rulează pe orice sistem. Nu depinde de aplicația Windows:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <!-- in xUnit v3, un proiect de teste este un program (are propriul Main, generat) -->
    <OutputType>Exe</OutputType>
    <IsPackable>false</IsPackable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="xunit.v3" Version="4.0.4" />
  </ItemGroup>

  <ItemGroup>
    <Using Include="Xunit" />
  </ItemGroup>

</Project>
```

`PackageReference` adaugă o dependență din **NuGet**, depozitul public de biblioteci .NET. La compilare, SDK-ul o descarcă automat. `<Using Include="Xunit" />` face spațiul de nume `Xunit` disponibil în toate fișierele.

Primele teste verifică structura soluției, în [tests/ELibrary.Tests/SolutionStructureTests.cs](../tests/ELibrary.Tests/SolutionStructureTests.cs):

```csharp
[Fact]
public void App_IsAWindowsFormsApplicationForDotNet10()
{
    var project = XDocument.Load(RepoPaths.File("src/ELibrary.App/ELibrary.App.csproj"));

    Assert.Equal("WinExe", Property(project, "OutputType"));
    Assert.Equal("net10.0-windows", Property(project, "TargetFramework"));
    Assert.Equal("true", Property(project, "UseWindowsForms"));
}

[Theory]
[InlineData("src/ELibrary.App/Program.cs")]
[InlineData("src/ELibrary.App/MainForm.cs")]
[InlineData("src/ELibrary.App/MainForm.Designer.cs")]
public void App_HasTheMainWindowFiles(string path)
{
    Assert.True(System.IO.File.Exists(RepoPaths.File(path)), $"lipseste {path}");
}
```

Clasa ajutătoare `RepoPaths` găsește rădăcina repository-ului urcând din folderul testelor până la `ELibrary.slnx`. Numele testelor urmează tiparul `Ce_SeVerifica`, ca raportul să se citească ușor.

### Rezultat

```powershell
dotnet test --solution ELibrary.slnx
```

```text
Running tests from D:\...\tests\ELibrary.Tests\bin\Debug\net10.0\ELibrary.Tests.dll (net10.0|x64)
D:\...\tests\ELibrary.Tests\bin\Debug\net10.0\ELibrary.Tests.dll (net10.0|x64) passed (1s 249ms)

Test run summary: Passed!
  total: 6
  failed: 0
  succeeded: 6
  skipped: 0
  duration: 1s 796ms
```

Teoria `App_HasTheMainWindowFiles` contează ca trei teste, câte unul pentru fiecare `InlineData`: de aceea totalul este 6.

## 1.8 Capcane frecvente

> [!WARNING]
> **Atenție**
>
> - **Modificări de mână în `InitializeComponent`**: designerul le poate rescrie. Codul vostru stă în `MainForm.cs`.
> - **Ștergerea unui handler din `MainForm.cs`** lasă abonarea (`Click += ...`) în designer, iar proiectul nu se mai compilează. Ștergeți abonarea din fereastra **Properties → Events** sau din `*.Designer.cs`.
> - **`dotnet test` fără `global.json`**: în .NET 10, xUnit v3 cere Microsoft Testing Platform, iar eroarea spune că *„Testing with VSTest target is no longer supported”*.
> - **Proiectul de teste cu referință la `ELibrary.App`**: testele ar deveni doar pentru Windows și n-ar mai rula pe GitHub. Logica testabilă va sta în `Core` și `Data`.
> - **Fișierele `bin/` și `obj/` puse în Git**: sunt rezultatul compilării și se recreează oricând.

## 1.9 Testează

1. Rulați aplicația cu `dotnet run --project src/ELibrary.App` (sau `F5` în Visual Studio, cu `ELibrary.App` ca proiect de pornire). Încercați meniul, `Alt+F4` și redimensionarea ferestrei.
2. Rulați testele .NET: `dotnet test --solution ELibrary.slnx` (în Visual Studio: **Test → Run All Tests**).
3. Rulați toate testele proiectului (baza de date și .NET):

   ```powershell
   powershell -ExecutionPolicy Bypass -File tests/ruleaza.ps1
   ```

## 1.10 Lucrează singur

Pornind de la `etapa-01`, adăugați proiectul `src/ELibrary.Core` (bibliotecă de clase `net10.0`), cu clasele modelului: `Book` (carte), `Copy` (exemplar), `Reader` (cititor) și `Loan` (împrumut), cu proprietățile coloanelor din Anexa A. Adăugați o regulă de validare pentru cititor: numele și prenumele sunt obligatorii, iar adresa de e-mail, dacă există, are forma `nume@domeniu`. Verificați cu testele din `etapa-02`.

## 1.11 Verificați-vă înțelegerea

> [!NOTE]
> **Verificați-vă înțelegerea**
>
> 1. Care este diferența dintre `net10.0` și `net10.0-windows`?
> 2. De ce clasa `MainForm` este `partial`?
> 3. Ce face `Application.Run`? Ce s-ar întâmpla fără el?
> 4. Prin ce diferă `[Theory]` de `[Fact]`?

<details>
<summary>Răspunsuri</summary>

**1.** `net10.0` rulează pe orice sistem; `net10.0-windows` doar pe Windows, dar are acces la bibliotecile de ferestre (Windows Forms).

**2.** Ca o singură clasă să fie scrisă în două fișiere: codul generat de designer (`MainForm.Designer.cs`) și codul nostru (`MainForm.cs`), fără să se amestece.

**3.** Afișează fereastra și pornește bucla de mesaje: așteaptă evenimentele și le trimite controalelor, până la închiderea ferestrei. Fără el, `Main` s-ar termina imediat și programul s-ar opri.

**4.** `[Fact]` este un singur test fără parametri; `[Theory]` este un test cu parametri, rulat pentru fiecare set de date dat cu `[InlineData]`.

</details>

## 1.12 Ce s-a schimbat

```powershell
git diff --stat etapa-00 etapa-01
```

Etapa adaugă:
- soluția `ELibrary.slnx`, `Directory.Build.props` și `global.json`;
- aplicația `src/ELibrary.App` (`Program.cs`, `MainForm`);
- proiectul de teste `tests/ELibrary.Tests`;
- instrumentul de capturi `scripts/Capturi`.

Scriptul `tests/ruleaza.ps1` compilează soluția și rulează testele .NET.
