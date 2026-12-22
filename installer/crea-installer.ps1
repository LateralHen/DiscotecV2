# Compila il programma e crea l'installer in pubblicazione\Discotec2-Setup-v<versione>.exe
# Uso: ./installer/crea-installer.ps1 -Versione 2.1.0
param([Parameter(Mandatory)][string]$Versione)
$ErrorActionPreference = 'Stop'
Set-Location (Join-Path $PSScriptRoot '..')

if (Test-Path pubblicazione) { Remove-Item pubblicazione -Recurse -Force }
dotnet publish Discotec2/Discotec2.csproj -c Release -r win-x86 --self-contained true "-p:Version=$Versione" -o pubblicazione/Discotec2
if ($LASTEXITCODE -ne 0) { throw 'Compilazione non riuscita' }

$db = Get-ChildItem pubblicazione -Recurse -Include *.mdb, *.accdb, *.db, *.ldb
if ($db) { throw "Il pacchetto contiene file di database: $db" }

$iscc = "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe"
if (-not (Test-Path $iscc)) {
  if (-not $env:CI) { throw 'Installa Inno Setup 6 da https://jrsoftware.org/isdl.php' }
  choco install innosetup --version=6.7.1 -y --no-progress
  if ($LASTEXITCODE -ne 0) { choco install innosetup -y --no-progress }
}
& $iscc /Qp "/DVersione=$Versione" installer/Discotec2.iss
if ($LASTEXITCODE -ne 0) { throw 'Creazione dell''installer non riuscita' }
