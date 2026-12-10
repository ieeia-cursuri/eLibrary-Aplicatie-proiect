# =====================================================================
# Pregateste pachetul de livrare al aplicatiei (Lucrarea 14):
#   1. citeste versiunea din Directory.Build.props si verifica faptul ca
#      CHANGELOG.md o descrie;
#   2. ruleaza toate testele (tests/ruleaza.ps1); daca un test pica, nu livreaza;
#   3. publica aplicatia cu profilul win-x64 (un singur .exe, cu .NET inclus);
#   4. pune in publish/eLibrary-<versiune>-win-x64.zip doar fisierele de livrat.
# Utilizare (din radacina proiectului, cu Docker pornit):
#   powershell -ExecutionPolicy Bypass -File scripts/livrare.ps1
#   ... -FaraTeste   fara testele cu baza de date (doar pentru incercari)
# =====================================================================
param([switch]$FaraTeste)

$ErrorActionPreference = "Stop"
$radacina = Split-Path -Parent $PSScriptRoot
Set-Location $radacina

# 1. versiunea: una singura, in Directory.Build.props (Lucrarea 13)
[xml]$props = Get-Content Directory.Build.props -Raw -Encoding UTF8
$versiune = @($props.Project.PropertyGroup | ForEach-Object { $_.Version } | Where-Object { $_ })[0]
if (-not $versiune) { throw "Directory.Build.props nu are <Version>." }
$istoric = Get-Content CHANGELOG.md -Raw -Encoding UTF8
if ($istoric -notmatch ("## \[" + [regex]::Escape($versiune) + "\]")) {
    throw "CHANGELOG.md nu descrie versiunea $versiune. Completati istoricul inainte de livrare."
}
Write-Host "eLibrary $versiune" -ForegroundColor Cyan

# 2. testele: nu se livreaza o versiune cu teste care pica
# (in Windows PowerShell 5.1, "Stop" ar transforma mesajele docker de pe stderr in erori)
$ErrorActionPreference = "Continue"
if ($FaraTeste) {
    Write-Host "Testele unitare (fara baza de date):"
    & "$radacina/tests/ruleaza.ps1" -FaraBaza
} else {
    Write-Host "Toate testele:"
    & "$radacina/tests/ruleaza.ps1"
}
if ($LASTEXITCODE -ne 0) { throw "Testele nu au trecut: pachetul nu se creeaza." }
$ErrorActionPreference = "Stop"
Set-Location $radacina

# 3. publicarea (setarile sunt in src/ELibrary.App/Properties/PublishProfiles/win-x64.pubxml)
Write-Host "Publicarea aplicatiei..."
dotnet publish src/ELibrary.App -p:PublishProfile=win-x64 --nologo -v q
if ($LASTEXITCODE -ne 0) { throw "dotnet publish a esuat." }

# 4. pachetul: copiem fisier cu fisier ce se livreaza. Nu copiem tot folderul publicat:
#    acolo poate ajunge appsettings.Local.json, cu parolele proprii ale programatorului.
$nume = "eLibrary-$versiune-win-x64"
$pachet = Join-Path $radacina "publish/$nume"
$arhiva = Join-Path $radacina "publish/$nume.zip"
if (Test-Path $pachet) { Remove-Item $pachet -Recurse -Force }
if (Test-Path $arhiva) { Remove-Item $arhiva -Force }
New-Item -ItemType Directory $pachet | Out-Null
Copy-Item publish/win-x64/ELibrary.App.exe, publish/win-x64/appsettings.json, CHANGELOG.md, scripts/livrare/CITESTE.txt -Destination $pachet
Compress-Archive -Path "$pachet/*" -DestinationPath $arhiva

Write-Host "Pachetul de livrare:" -ForegroundColor Green
Get-ChildItem $pachet | ForEach-Object { "  {0,-22} {1,14:N0} octeti" -f $_.Name, $_.Length }
"  {0} ({1:N1} MB)" -f "publish/$nume.zip", ((Get-Item $arhiva).Length / 1MB)
