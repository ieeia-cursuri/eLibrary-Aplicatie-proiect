# =====================================================================
# Ruleaza testele proiectului: Windows PowerShell 5.1 sau PowerShell 7
# (Windows, Linux, macOS, GitHub Actions).
#   1. porneste un server Oracle XE gol, separat (containerul elib-app-test,
#      portul local 1524);
#   2. creeaza baza aplicatiei din sql/NN_*.sql (Anexa A) si ruleaza
#      verificarile din tests/db/*.sql;
#   3. daca exista solutia .NET (ELibrary.slnx): o compileaza si ruleaza
#      testele ei (dotnet test), cu baza de test;
#   4. opreste si sterge serverul de test.
# Utilizare (din radacina proiectului):
#   powershell -ExecutionPolicy Bypass -File tests/ruleaza.ps1
#   ... -PastreazaServerul   nu opri containerul la final (pentru depanare)
#   ... -FaraBaza            doar testele care nu au nevoie de Oracle
# =====================================================================
param([switch]$PastreazaServerul, [switch]$FaraBaza)

$radacina = Split-Path -Parent $PSScriptRoot
Set-Location $radacina
$compose = @("compose", "-f", "tests/docker-compose.test.yml", "-p", "elib-app-test")
$portTest = if ($env:TEST_DB_PORT) { $env:TEST_DB_PORT } else { "1524" }
$esecuri = 0

function Invoke-Fisier([string]$fisier) {
    $cale = $fisier -replace '\\', '/'
    $iesire = & docker exec elib-app-test bash /proiect/tests/sqlplus.sh $cale 2>&1
    if ($LASTEXITCODE -ne 0) {
        Write-Host "  [ESEC] $cale" -ForegroundColor Red
        $iesire | ForEach-Object { Write-Host "         $_" }
        return $false
    }
    Write-Host "  [OK]   $cale" -ForegroundColor Green
    return $true
}

if (-not $FaraBaza) {
    Write-Host "Pornesc serverul de test (elib-app-test, portul $portTest)..."
    & docker @compose up -d --wait 2>&1 | Out-Null
    $pornit = ($LASTEXITCODE -eq 0)
    if ($pornit) {
        & docker exec elib-app-test bash /proiect/tests/sqlplus.sh --asteapta
        $pornit = ($LASTEXITCODE -eq 0)
    }
    if (-not $pornit) {
        Write-Host "Nu pot porni containerul de test. Este pornit Docker?" -ForegroundColor Red
        exit 1
    }
}

try {
    if (-not $FaraBaza) {
        Write-Host "Fisierul docker-compose.yml:"
        $err = & docker compose -f docker-compose.yml config -q 2>&1
        if ($LASTEXITCODE -eq 0) { Write-Host "  [OK]   docker-compose.yml este valid" -ForegroundColor Green }
        else { Write-Host "  [ESEC] docker-compose.yml: $err" -ForegroundColor Red; $esecuri++ }

        Write-Host "Baza aplicatiei (sql/):"
        foreach ($s in Get-ChildItem sql -Filter "*.sql" | Where-Object { $_.Name -match '^\d\d_' } | Sort-Object Name) {
            if (-not (Invoke-Fisier ("sql/" + $s.Name))) { $esecuri++ }
        }
        if ($esecuri -eq 0) {
            Write-Host "Verificarile bazei (tests/db/):"
            foreach ($t in Get-ChildItem tests/db -Filter "*.sql" | Sort-Object Name) {
                if (-not (Invoke-Fisier ("tests/db/" + $t.Name))) { $esecuri++ }
            }
        }
    }

    if ($esecuri -eq 0 -and (Test-Path "ELibrary.slnx")) {
        Write-Host "Solutia .NET (dotnet test):"
        # testele de integrare se conecteaza la baza de test (vezi tests/ELibrary.Tests/TestDatabase.cs)
        # (cu -FaraBaza variabila lipseste, iar testele [DbFact] sunt sarite)
        if ($FaraBaza) { Remove-Item Env:ELIB_ConnectionStrings__Biblioteca -ErrorAction SilentlyContinue }
        else { $env:ELIB_ConnectionStrings__Biblioteca = "User Id=bib_6403_1;Password=Bib6403_1;Data Source=localhost:$portTest/XEPDB1" }
        & dotnet test --solution ELibrary.slnx
        if ($LASTEXITCODE -ne 0) { Write-Host "  [ESEC] dotnet test" -ForegroundColor Red; $esecuri++ }
        else { Write-Host "  [OK]   dotnet test" -ForegroundColor Green }
    }
}
finally {
    if (-not $FaraBaza -and -not $PastreazaServerul) { & docker @compose down 2>&1 | Out-Null }
}

if ($esecuri -eq 0) {
    Write-Host "TOATE TESTELE AU TRECUT." -ForegroundColor Green
    exit 0
}
Write-Host "$esecuri pas(i) cu erori." -ForegroundColor Red
exit 1
